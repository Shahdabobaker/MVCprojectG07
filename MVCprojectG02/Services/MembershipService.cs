using AutoMapper;
using MVCprojectG02.Repositories;
using MVCprojectG02.ViewModels;

namespace MVCprojectG02.Services;

public class MembershipService : IMembershipService
{
    private readonly IMembershipRepository _membershipRepository;
    private readonly IMemberRepository _memberRepository;
    private readonly IPlanRepository _planRepository;
    private readonly IMapper _mapper;

    public MembershipService(
        IMembershipRepository membershipRepository,
        IMemberRepository memberRepository,
        IPlanRepository planRepository,
        IMapper mapper)
    {
        _membershipRepository = membershipRepository;
        _memberRepository = memberRepository;
        _planRepository = planRepository;
        _mapper = mapper;
    }

    public IEnumerable<MembershipViewModel> GetAllMemberships()
    {
        var memberships = _membershipRepository.GetAllWithMemberAndPlan();
        return _mapper.Map<IEnumerable<MembershipViewModel>>(memberships);
    }

    public IEnumerable<MemberSelectListViewModel> GetMembersForSelect()
    {
        return _memberRepository.GetMembersWithoutActiveMembership()
                                .Select(m => new MemberSelectListViewModel { Id = m.Id, Name = m.Name })
                                .ToList();
    }

    public IEnumerable<PlanSelectListViewModel> GetPlansForSelect()
    {
        return _planRepository.GetAll()
                              .Where(p => p.IsActive)
                              .Select(p => new PlanSelectListViewModel { Id = p.Id, Name = p.Name })
                              .ToList();
    }
}