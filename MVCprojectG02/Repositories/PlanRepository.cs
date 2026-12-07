using MVCprojectG02.Contexts;
using MVCprojectG02.Entities;

namespace MVCprojectG02.Repositories;

public class PlanRepository : GenericRepository<Plan>, IPlanRepository
{
    public PlanRepository(GymDbContext dbContext) : base(dbContext)
    {

    }

    public bool HasActiveMemberships(int planId)
    {
        return _dbContext.Memberships.Any(m => m.PlanId == planId && m.EndDate > DateTime.Now);
    }
}