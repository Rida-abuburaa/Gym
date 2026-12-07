using Gym.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Reflection;

namespace Gym.context
{
    public class GymDbcontext: DbContext
    {
      

       public GymDbcontext(DbContextOptions<GymDbcontext> options):base(options)
        {
        }




        #region
        protected override void OnModelCreating(ModelBuilder modelBuilder) //Fluent API
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        }
        #endregion


        #region Dbset 

        public DbSet<Trainer> Trainers { get; set; }

        public DbSet <Member> Members { get; set; }

        public DbSet  <MemberShip> MemberShips { get; set; }

        public DbSet <Plan> Plans { get; set; } 

        public DbSet <Session> Sessions { get; set; }















        #endregion
    }
}
