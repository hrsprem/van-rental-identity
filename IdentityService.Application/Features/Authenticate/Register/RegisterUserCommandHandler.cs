using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using IdentityService.Application.Interfaces;
using IdentityService.Domain.Entities;

namespace IdentityService.Application.Features.Authenticate.Register
{
    public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, Guid>
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;

        public RegisterUserCommandHandler(IUserRepository userRepository, IPasswordHasher passwordHasher)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
        }

        public async Task<Guid> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            // 1. Validate Business Rule: Email must be unique
            if (!await _userRepository.IsEmailUniqueAsync(request.Email))
            {
                throw new InvalidOperationException("Email is already in use.");
            }

            // 2. Hash Password 
            // (Note: We will use a proper hashing library like BCrypt in production, using a placeholder for now)
            string passwordHash = _passwordHasher.Hash(request.Password);

            // 3. Create Entity using the Domain Factory Method
            var user = User.Create(request.FirstName, request.LastName, request.Email, passwordHash);

            // 4. Persist to Database
            await _userRepository.AddAsync(user);
            await _userRepository.SaveChangesAsync();

            return user.Id;
        }
    }
}
