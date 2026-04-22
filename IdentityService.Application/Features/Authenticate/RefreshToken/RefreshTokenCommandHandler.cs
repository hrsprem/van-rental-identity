// IdentityService.Application/Features/Authenticate/RefreshTokenCommandHandler.cs
using MediatR;
using IdentityService.Application.Interfaces;

namespace IdentityService.Application.Features.Authenticate
{
    public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, AuthResult>
    {
        private readonly IUserRepository _userRepository;
        private readonly IJwtTokenGenerator _tokenGenerator;

        public RefreshTokenCommandHandler(
            IUserRepository userRepository,
            IJwtTokenGenerator tokenGenerator)
        {
            _userRepository = userRepository;
            _tokenGenerator = tokenGenerator;
        }

        public async Task<AuthResult> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
        {
            // 1. Extract claims from the expired access token
            var principal = _tokenGenerator.GetPrincipalFromExpiredToken(request.AccessToken);
            var userIdString = principal?.Claims.FirstOrDefault(c => c.Type == System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (!Guid.TryParse(userIdString, out Guid userId))
            {
                throw new UnauthorizedAccessException("Invalid token claims.");
            }

            // 2. Fetch the user via the interface in your Application layer
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null || user.RefreshToken != request.RefreshToken || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
            {
                throw new UnauthorizedAccessException("Invalid or expired refresh token.");
            }

            // 3. Generate new tokens (Token Rotation)
            var newAccessToken = _tokenGenerator.GenerateToken(user);
            var newRefreshToken = _tokenGenerator.GenerateRefreshToken();

            // 4. Update the entity state
            user.UpdateRefreshToken(newRefreshToken, DateTime.UtcNow.AddDays(7));

            await _userRepository.UpdateAsync(user);
            // Assuming SaveChangesAsync is handled by a UnitOfWork pipeline behavior or called directly on the repo
            await _userRepository.SaveChangesAsync();

            return new AuthResult(newAccessToken, newRefreshToken, user.Email);
        }
    }
}