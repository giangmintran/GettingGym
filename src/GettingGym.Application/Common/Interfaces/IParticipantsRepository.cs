using GettingGym.Application.Profiles.Common;
using GettingGym.Domain.ParticipantAggregate;

namespace GettingGym.Application.Common.Interfaces;

public interface IParticipantsRepository
{
    public Task AddParticipantAsync(Participant participant);
    Task<Participant?> GetByIdAsync(Guid id);
    public Task<Profile?> GetProfileByUserIdAsync(Guid userId);
    Task<List<Participant>> ListByIdsAsync(List<Guid> ids);
    Task UpdateAsync(Participant participant);
    Task UpdateRangeAsync(List<Participant> participants);
}