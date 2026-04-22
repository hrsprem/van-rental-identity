using MediatR;
using IdentityService.Application.Interfaces;

namespace IdentityService.Application.Features.Users.GetProfile;

public class GetProfileQueryHandler : IRequestHandler<GetProfileQuery, UserProfileResponse>
{
    private readonly IUserRepository _userRepository;

    public GetProfileQueryHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UserProfileResponse> Handle(GetProfileQuery request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.UserId);

        if (user is null)
        {
            throw new KeyNotFoundException("User profile not found.");
        }

        return new UserProfileResponse(user.Id, user.FirstName, user.LastName, user.Email);
    }
}