using MVCprojectG02.Entities;

namespace MVCprojectG02.Repositories;

public interface IMembershipRepository : IGenericRepository<Membership>
{
    IEnumerable<Membership> GetAllWithMemberAndPlan();
    DateTime? GetLatestEndDate(int memberId);
    Membership? GetCurrentByMemberId(int memberId);
}