using ErrorOr;
using GettingGym.Application.Common.Interfaces;
using GettingGym.Domain.GymAggregate;
using MediatR;

namespace GettingGym.Application.Gyms.Queries.GetGym
{
    public class GetGymQueryHandler : IRequestHandler<GetGymQuery, ErrorOr<Gym>>
    {
        private readonly IGymsRepository _gymsRepository;
        private readonly ISubscriptionsRepository _subscriptionsRepository;

        public GetGymQueryHandler(IGymsRepository gymsRepository, ISubscriptionsRepository subscriptionsRepository)
        {
            _gymsRepository = gymsRepository;
            _subscriptionsRepository = subscriptionsRepository;
        }

        public async Task<ErrorOr<Gym>> Handle(GetGymQuery request, CancellationToken cancellationToken)
        {
            if (await _subscriptionsRepository.ExistsAsync(request.SubscriptionId))
            {
                return Error.NotFound(description: "Subscription not found");
            }

            if (await _gymsRepository.GetByIdAsync(request.GymId) is not Gym gym)
            {
                return Error.NotFound(description: "Gym not found");
            }

            return gym;
        }
    }
}
