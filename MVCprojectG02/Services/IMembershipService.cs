using MVCprojectG02.ViewModels;

namespace MVCprojectG02.Services;

public interface IMembershipService
{
    IEnumerable<MembershipViewModel> GetAllMemberships();
    IEnumerable<MemberSelectListViewModel> GetMembersForSelect();
    IEnumerable<PlanSelectListViewModel> GetPlansForSelect();
}