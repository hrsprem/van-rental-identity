// IdentityService.Application/Features/Authenticate/RefreshTokenCommand.cs
using MediatR;

namespace IdentityService.Application.Features.Authenticate
{
    public record RefreshTokenCommand(string AccessToken, string RefreshToken) : IRequest<AuthResult>;

    public record AuthResult(string AccessToken, string RefreshToken, string Email);
}