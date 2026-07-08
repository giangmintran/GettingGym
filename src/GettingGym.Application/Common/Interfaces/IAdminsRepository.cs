using GettingGym.Application.Profiles.Common;
using GettingGym.Domain.AdminAggregate;

namespace GettingGym.Application.Common.Interfaces;

public interface IAdminsRepository
{
    Task AddAdminAsync(Admin participant);
    Task<Profile?> GetProfileByUserIdAsync(Guid userId);
    Task<Admin?> GetByIdAsync(Guid adminId);
    Task UpdateAsync(Admin admin);
}