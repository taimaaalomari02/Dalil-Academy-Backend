using Dalil_Academy.core.Security;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dalil_Academy.Infra.Security
{
    public class BCryptPasswordHasher : IPasswordHasher
    {
        public string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password);
        

        public bool Verify(string password, string hash) => BCrypt.Net.BCrypt.Verify(password, hash);
        
    }
}
