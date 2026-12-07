using Microsoft.EntityFrameworkCore;
using MVCprojectG02.Contexts;
using MVCprojectG02.Entities;

namespace MVCprojectG02.Repositories;

public class MembershipRepository : GenericRepository<Membership>, IMembershipRepository
{
    public MembershipRepository(GymDbContext dbContext) : base(dbContext)
    {
    }

    public IEnumerable<Membership> GetAllWithMemberAndPlan()
    {
        return _dbContext.Memberships
                         .AsNoTracking()
                         .Include(m => m.Member)
                         .Include(m => m.Plan)
                         .OrderBy(m => m.StartDate)
                         .ToList();
    }
}