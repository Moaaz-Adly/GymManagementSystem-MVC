using GymManagementDAL.Data.Context;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDAL.Repositories.Classes
{
    public class MembershipRepository : GenaricRepository<MemberShip>, IMembershipRepository
    {
        private readonly GYMDbContext dbContext;

        public MembershipRepository(GYMDbContext dbContext) : base(dbContext) 
        {
            this.dbContext = dbContext;
        }
        public IEnumerable<MemberShip> GetAllMembershipsWithMembersAndPlans(Func<MemberShip, bool>? filter = null)
        {
            var Memberships = dbContext.MemberShips.Include(x=>x.Member).Include(x=>x.Plan)
                .Where(filter ?? (_=> true));

            return Memberships.ToList();

            
        }

        public MemberShip? GetFirstOrDefault(Func<MemberShip, bool>? filter = null)
        {
            var membership = dbContext.MemberShips.Include(m => m.Member).Include(m => m.Plan)
                            .FirstOrDefault(filter ?? (_ => true));
            return membership;
        }
    }
}
