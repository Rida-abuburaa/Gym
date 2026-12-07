using Gym.context;
using Gym.Entities;
using Gym.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym.Repositories.Classes
{
    public class MemberShipRepostory : IMemberShipRepository
    {
        public GymDbcontext Dbcontext { get; }
        public MemberShipRepostory(GymDbcontext dbcontext)
        {
           this.Dbcontext = dbcontext;
        }

       

        public async Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> expression, CancellationToken ct = default)
        {
           return await Dbcontext.MemberShips.AnyAsync(expression, ct);
        }
    }
}
