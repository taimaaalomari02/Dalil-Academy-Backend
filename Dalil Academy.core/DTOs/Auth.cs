using System;
using System.Collections.Generic;
using System.Text;

namespace Dalil_Academy.core.DTOs
{
    public class Auth
    {
        public record LoginRequestDto(string Email,string Password);
        public record LoginResponsetDto(string Token, DateTime ExpiresAt);
        public record RegisterRequestDto(string Email, string Password, string FullName, string PhoneNumber);

    }
}
