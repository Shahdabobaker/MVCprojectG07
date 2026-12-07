using AutoMapper;
using MVCprojectG02.Entities;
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

    public bool CreateMembership(CreateMemberShipViewModel model, out string? error)
    {
        error = null;

        var member = _memberRepository.GetById(model.MemberId);
        if (member is null)
        {
            error = "Member was not found.";
            return false;
        }

        var plan = _planRepository.GetById(model.PlanId);
        if (plan is null)
        {
            error = "Plan was not found.";
            return false;
        }

        if (!plan.IsActive)
        {
            error = "This plan is not active.";
            return false;
        }

        var start = model.StartDate?.Date ?? DateTime.Today;
        if (start < DateTime.Today)
        {
            error = "Start date cannot be in the past.";
            return false;
        }

        var latestEnd = _membershipRepository.GetLatestEndDate(model.MemberId);
        if (latestEnd.HasValue && latestEnd.Value > start)
            start = latestEnd.Value;

        var membership = new Membership
        {
            MemberId = model.MemberId,
            PlanId = model.PlanId,
            StartDate = start,
            EndDate = start.AddDays(plan.DurationDays)
        };

        if (_membershipRepository.Add(membership) <= 0)
        {
            error = "Failed to create the membership.";
            return false;
        }

        return true;
    }

    public bool CancelMembership(int memberId, out string? error)
    {
        error = null;

        var membership = _membershipRepository.GetCurrentByMemberId(memberId);
        if (membership is null)
        {
            error = "No active or upcoming membership to cancel.";
            return false;
        }

        int result;

        if (membership.StartDate > DateTime.Now)
        {
            result = _membershipRepository.Delete(membership);
        }
        else
        {
            membership.EndDate = DateTime.Now;
            membership.UpdatedAt = DateTime.Now;
            result = _membershipRepository.Update(membership);
        }
        if (result <= 0)
        {
            error = "Failed to cancel the membership.";
            return false;
        }

        return true;
    }
}