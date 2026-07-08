using GettingGym.Application.Profiles.Common;
using GettingGym.Domain.TrainerAggregate;

namespace GettingGym.Application.Common.Interfaces;

public interface ITrainersRepository
{
    Task AddTrainerAsync(Trainer trainer);
    Task<Trainer?> GetByIdAsync(Guid trainerId);
    Task<Profile?> GetProfileByUserIdAsync(Guid userId);
    Task UpdateAsync(Trainer trainer);
}