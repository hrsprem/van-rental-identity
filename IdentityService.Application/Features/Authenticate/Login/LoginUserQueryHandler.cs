using IdentityService.Application.Interfaces;
using MediatR;

namespace IdentityService.Application.Features.Authenticate.Login;

public class LoginUserQueryHandler : IRequestHandler<LoginUserQuery, string>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public LoginUserQueryHandler(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator jwtTokenGenerator)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<string> Handle(LoginUserQuery request, CancellationToken cancellationToken)
    {
        // 1. Fetch the user
        var user = await _userRepository.GetByEmailAsync(request.Email);

        // 2. Validate user exists
        if (user is null)
        {
            throw new UnauthorizedAccessException("Invalid credentials.");
        }

        // 3. Verify the password
        if (!_passwordHasher.Verify(user.PasswordHash, request.Password))
        {
            throw new UnauthorizedAccessException("Invalid credentials.");
        }

        // 4. Generate and return the JWT
        return _jwtTokenGenerator.GenerateToken(user);
    }
}