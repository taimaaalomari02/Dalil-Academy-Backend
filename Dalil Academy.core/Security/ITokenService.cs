using Dalil_Academy.core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dalil_Academy.core.Security
{
    public interface ITokenService
    {
        (string Token, DateTime ExpiresAt) CreateToken(User user);//tuple to return both token and expiration date
    }
}
