using Dalil_Academy.core.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static Dalil_Academy.core.DTOs.Auth;

namespace Dalil_AcademyApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuthService auth) : ControllerBase
    {
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<LoginResponsetDto>> Login(LoginRequestDto dto)
            => Ok(await auth.LogInAsync(dto));


        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<ActionResult<LoginResponsetDto>> Register(RegisterRequestDto dto)
        => Ok(await auth.RegisterAsync(dto));


    }
}