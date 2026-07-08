using ErrorOr;
using GettingGym.Domain.SessionAggregate;
using MediatR;

namespace GettingGym.Application.Sessions.Queries.GetSession
{

    public record GetSessionQuery(Guid RoomId, Guid SessionId)
        : IRequest<ErrorOr<Session>>;
}
