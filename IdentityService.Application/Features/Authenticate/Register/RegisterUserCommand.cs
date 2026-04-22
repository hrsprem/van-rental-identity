using System;
using System.Collections.Generic;
using System.Text;
using MediatR;

namespace IdentityService.Application.Features.Authenticate.Register
{
    public class RegisterUserCommand : IRequest<Guid>
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
