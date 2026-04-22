using IdentityService.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using BCrypt.Net;

namespace IdentityService.Infrastructure.Features.Authenticate
{
    public class BCryptPasswordHasher : IPasswordHasher
    {
        public string Hash(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        public bool Verify(string passwordHash, string inputPassword)
        {
            return BCrypt.Net.BCrypt.Verify(inputPassword, passwordHash);
        }
    }
}
