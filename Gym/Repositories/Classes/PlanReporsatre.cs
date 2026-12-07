using Gym.context;
using Gym.Entities;
using Gym.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Gym.Repositories.Classes
{
    public class PlanReporsatre:IPlanRepositeris
    {
        private readonly GymDbcontext dbcontext;
        public PlanReporsatre(GymDbcontext dbcontext)
        {
            this.dbcontext= dbcontext; 

        }
        public  async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
        {
            return await dbcontext.Plans.AsNoTracking().ToListAsync();
        }

        public async Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await dbcontext.Plans.FindAsync([id], ct);
        }

        public async Task<int> updateAsync(CancellationToken ct = default)
        {
            try
            {
                return await dbcontext.SaveChangesAsync(ct);

            }
            catch (Exception ex) {
                Console.WriteLine(ex.Message);
                return 0;
            
            }
            
        }
    }
}
