using Gym.Entities;
using System.Linq.Expressions;

namespace Gym.Repositories.Interfaces
{
    public interface IMemberShipRepository
    {
        Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> expression, CancellationToken ct = default);
    }
}
