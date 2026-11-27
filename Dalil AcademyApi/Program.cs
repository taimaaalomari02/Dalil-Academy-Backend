using Dalil_Academy.core.Repository;
using Dalil_Academy.core.Security;
using Dalil_Academy.core.Service;
using Dalil_Academy.core.Storage;
using Dalil_Academy.Infra.Repository;
using Dalil_Academy.Infra.Security;
using Dalil_Academy.Infra.Service;
using Dalil_Academy.Infra.Storage;
using DalilAcademy.API.Middleware;
using DalilAcademy.Core.Repository;
using DalilAcademy.Core.Service;
using DalilAcademy.Core.Validators;
using DalilAcademy.Infra.Data;
using DalilAcademy.Infra.Repository;
using DalilAcademy.Infra.Service;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Text;
public partial class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new()
            {
                Title = "Dalil Academy LMS API",
                Version = "v1",
                Description = "Learning Management System API built with ASP.NET Core 10"
            });
            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Description = "Paste the token from /api/Auth/login"
            });
            options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("Bearer", document)] = []
            });
        }); 

        // Database
        builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString(
                   "DefaultConnection")));

        //passwrd hasher
        builder.Services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();//one instance for all application

        //currency converter
        builder.Services.AddHttpClient<ICurrencyService, CurrencyService>(client =>
               client.BaseAddress = new Uri($"{builder.Configuration["ExchangeRate:BaseUrl"]}" +
               $"{builder.Configuration["ExchangeRate:ApiKey"]}/"));

        //Authservice
        builder.Services.AddScoped<IAuthService, AuthService>();
        //tokenservice
        builder.Services.AddScoped<ITokenService, JwtTokenService>();
        //imageservice
        builder.Services.AddScoped<IImageService, LocalImageService>();

        //paypal 
        builder.Services.Configure<PaypalSettings>(builder.Configuration.GetSection("PayPal"));

        builder.Services.AddHttpClient<IPaymentGateway, PayPalPaymentGateway>((sp, client) =>
        {
            var baseUrl = builder.Configuration["PayPal:BaseUrl"]!;
            client.BaseAddress = new Uri(baseUrl);
            client.DefaultRequestHeaders.Accept.Add(
                new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json")); 
        });


        // Repositories
        builder.Services.AddScoped<ICourseRepository, EfCourseRepository>();
        builder.Services.AddScoped<IStudentRepository, StudentRepository>();
        builder.Services.AddScoped<IInstructorRepository,InstructorRepository>();
        builder.Services.AddScoped<IEnrollmentRepository,EnrollmentRepository>();
        builder.Services.AddScoped<IUserRepository,UserRepository>();
        builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();

        // Services
        builder.Services.AddScoped<ICourseService,CourseService>();
        builder.Services.AddScoped<IStudentService, StudentService>();
        builder.Services.AddScoped<IInstructorService,InstructorService>();
        builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();
        builder.Services.AddScoped<IPaymentService, PaymentService>();


        //FluentValidation (assembly)=> one line registers every validator in Core
        builder.Services.AddValidatorsFromAssemblyContaining<CreateCourseDtoValidator>();

        //global error handling with ProblemDetails
        builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
        builder.Services.AddProblemDetails();
        // JWT Settings
        var jwt = builder.Configuration.GetSection("jwt").Get<JwtSettings>()!;
        builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("jwt"));
        builder.Services
        .AddAuthentication(JwtBearerDefaults.AuthenticationScheme) // [Authorize] uses JWT by defaul
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = jwt.Issuer,
                ValidAudience = jwt.Audience,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
                ClockSkew = TimeSpan.FromMinutes(1) // default is 5 minutes!
            };
        });
        builder.Services.AddAuthorization();
        var app = builder.Build();

        // Must be first in the pipeline so it catches everything after it
        app.UseExceptionHandler();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }
        app.UseExceptionHandler();
        app.UseHttpsRedirection();
        app.UseStaticFiles();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();

        app.Run();
    }
}