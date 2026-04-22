using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace IdentityService.Application.Features.Authenticate.Login
{
    
    public record LoginUserQuery(string Email, string Password) : IRequest<string>;
}
