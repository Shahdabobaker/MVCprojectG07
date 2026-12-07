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

    public DateTime? GetLatestEndDate(int memberId)
    {
        return _dbContext.Memberships
                         .Where(m => m.MemberId == memberId && m.EndDate > DateTime.Now)
                         .Max(m => (DateTime?)m.EndDate);
    }

    public Membership? GetCurrentByMemberId(int memberId)
    {
        return _dbContext.Memberships
                         .Where(m => m.MemberId == memberId && m.EndDate > DateTime.Now)
                         .OrderBy(m => m.StartDate)
                         .FirstOrDefault();
    }
}