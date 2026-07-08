using ErrorOr;
using GettingGym.Domain.Profiles;
using MediatR;

namespace GettingGym.Application.Profiles.Commands.CreateProfile
{
    public record CreateProfileCommand(ProfileType ProfileType, Guid UserId)
    : IRequest<ErrorOr<Guid>>;
}
