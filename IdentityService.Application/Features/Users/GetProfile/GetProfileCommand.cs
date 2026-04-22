using MediatR;

namespace IdentityService.Application.Features.Users.GetProfile;

// The DTO to safely return user data
public record UserProfileResponse(Guid Id, string FirstName, string LastName, string Email);

// The Query (Notice it takes a Guid, not an Email!)
public record GetProfileQuery(Guid UserId) : IRequest<UserProfileResponse>;