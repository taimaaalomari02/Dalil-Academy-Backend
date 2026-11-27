using Dalil_Academy.core.Entities;
using Dalil_Academy.core.Repository;
using Dalil_Academy.core.Security;
using Dalil_Academy.core.Service;
using DalilAcademy.Core.Entities;
using DalilAcademy.Core.Repository;
using System;
using System.Collections.Generic;
using System.Text;
using static Dalil_Academy.core.DTOs.Auth;

namespace Dalil_Academy.Infra.Service
{
    public class AuthService(IUserRepository users,
        IPasswordHasher hasher, IStudentRepository students, ITokenService tokens) : IAuthService
    {
        public async Task<LoginResponsetDto> LogInAsync(LoginRequestDto dto)
        {
            var user = await users.GetByEmailAsync(dto.Email);
            if(user is null || !hasher.Verify(dto.Password,user.PasswordHash))
                throw new UnauthorizedAccessException("Invalid Emaiil or password");
            var (token, expiresAt) = tokens.CreateToken(user);
            return new LoginResponsetDto(token, expiresAt);
        }
        public async Task<LoginResponsetDto> RegisterAsync(RegisterRequestDto dto)
        {
            var existingUser = await users.GetByEmailAsync(dto.Email);
            if (existingUser is not null)
                throw new DalilAcademy.Core.Exceptions.ConflictException("A user with this email already exists.");

            var hashedPassword = hasher.Hash(dto.Password);

            var newStudent = new Student
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                User = new User
                {
                    Email = dto.Email,
                    PasswordHash = hashedPassword,
                    Role = Roles.Student 
                }
            };

            await students.CreateAsync(newStudent);

            var (token, expiresAt) = tokens.CreateToken(newStudent.User);
            return new LoginResponsetDto(token, expiresAt);
        }

    }
}
