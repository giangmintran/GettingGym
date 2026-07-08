using ErrorOr;
using GettingGym.Application.Profiles.Common;
using MediatR;

namespace GettingGym.Application.Profiles.Queries.ListProfiles
{
    public record ListProfilesQuery(Guid UserId) : IRequest<ErrorOr<List<Profile>>>;
}
