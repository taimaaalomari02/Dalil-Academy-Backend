using Dalil_Academy.core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dalil_Academy.core.Repository
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);
    }
}
