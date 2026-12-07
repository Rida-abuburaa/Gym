using Gym.Entities;

namespace Gym.Repositories.Interfaces
{
    public interface IPlanRepositeris
    {

        Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default);

        Task<Plan?> GetByIdAsync(int id , CancellationToken ct = default);

        Task<int> updateAsync(CancellationToken ct = default);
    }
}
