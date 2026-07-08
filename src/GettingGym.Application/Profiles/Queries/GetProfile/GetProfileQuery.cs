using ErrorOr;
using GettingGym.Application.Profiles.Common;
using GettingGym.Domain.Profiles;
using MediatR;

namespace GettingGym.Application.Profiles.Queries.GetProfile
{
    public record GetProfileQuery(Guid UserId, ProfileType ProfileType) : IRequest<ErrorOr<Profile?>>;
}
