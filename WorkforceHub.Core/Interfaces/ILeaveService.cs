using WorkforceHub.Core.Entities;

namespace WorkforceHub.Core.Interfaces
{
    public interface ILeaveService
    {
        Task<IEnumerable<Leave>> GetAllLeavesAsync();

        Task<Leave?> GetLeaveByIdAsync(int id);

        Task AddLeaveAsync(Leave leave);

        Task UpdateLeaveAsync(Leave leave);

        Task DeleteLeaveAsync(int id);
    }
}