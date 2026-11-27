using System;
using System.Collections.Generic;
using System.Text;
using static Dalil_Academy.core.DTOs.Auth;

namespace Dalil_Academy.core.Service
{
    public interface IAuthService
    {
        Task<LoginResponsetDto> LogInAsync(LoginRequestDto dto);
        Task<LoginResponsetDto> RegisterAsync(RegisterRequestDto dto);
    }
}
