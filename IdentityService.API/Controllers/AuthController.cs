using IdentityService.Application.Features.Authenticate;
using IdentityService.Application.Features.Authenticate.Login;
using IdentityService.Application.Features.Authenticate.Register;
using IdentityService.Application.Features.Users.GetProfile;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace IdentityService.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;

        // Inject MediatR
        // The API knows nothing about SQL Server!
        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterUserCommand command)
        {
            // MediatR takes this command and automatically routes
            var userId = await _mediator.Send(command);

            return Ok(new { Message = "User registered successfully", UserId = userId });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            // 1. Map the incoming HTTP request to our internal Query
            var query = new LoginUserQuery(request.Email, request.Password);

            // 2. Send it to MediatR (which routes it to LoginUserQueryHandler)
            var token = await _mediator.Send(query);

            // 3. Return the JWT to the client
            return Ok(new { Token = token });
        }

        [Authorize] // <--- THIS IS THE BOUNCER
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            // 1. Extract the User ID directly from the JWT Claims
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized("Invalid token claims.");
            }

            // 2. Send the Query to MediatR
            var query = new GetProfileQuery(userId);
            var profile = await _mediator.Send(query);

            // 3. Return the safe DTO
            return Ok(profile);
        }
        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequest request)
        {
            var cleanAccessToken = request.AccessToken.Replace("Bearer ", string.Empty).Trim();
            var command = new RefreshTokenCommand(cleanAccessToken, request.RefreshToken);

            try
            {
                var result = await _mediator.Send(command);
                return Ok(result);
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized();
            }
        }
    }

    // A simple record to shape the incoming JSON request body
    public record LoginRequest(string Email, string Password);
    public record RefreshTokenRequest(string AccessToken, string RefreshToken);
}
