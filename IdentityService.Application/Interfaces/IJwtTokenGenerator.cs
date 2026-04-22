using IdentityService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Security.Principal;
using System.Text;

namespace IdentityService.Application.Interfaces
{
    public interface IJwtTokenGenerator
    {
        string GenerateToken(User user);
        string GenerateRefreshToken();
       ClaimsPrincipal GetPrincipalFromExpiredToken(string refreshtoken);
    }
}
