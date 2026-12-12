using AutoMapper;
using MVCprojectG02.Entities;
using MVCprojectG02.ViewModels;

namespace MVCprojectG02.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Member, MemberViewModel>()
            .ForMember(d => d.Gender, o => o.MapFrom((s, d) => s.Gender.ToString()));

        CreateMap<Membership, MembershipViewModel>()
            .ForMember(d => d.MemberName, o => o.MapFrom((s, d) => s.Member.Name))
            .ForMember(d => d.PlanName, o => o.MapFrom((s, d) => s.Plan.Name));

        CreateMap<Member, MemberDetailsViewModel>()
            .ForMember(d => d.Gender, o => o.MapFrom((s, d) => s.Gender.ToString()))
            .ForMember(d => d.DateOfBirth, o => o.MapFrom((s, d) => s.DateOfBirth.ToShortDateString()))
            .ForMember(d => d.Address, o => o.MapFrom((s, d) =>
                $"{s.Address.BuildingNumber} - {s.Address.Street} - {s.Address.City}"))
            .ForMember(d => d.PlanName, o => o.MapFrom((s, d) => LatestMembership(s)?.Plan.Name))
            .ForMember(d => d.MembershipStartDate, o => o.MapFrom((s, d) => LatestMembership(s)?.StartDate.ToShortDateString()))
            .ForMember(d => d.MembershipEndDate, o => o.MapFrom((s, d) => LatestMembership(s)?.EndDate.ToShortDateString()))
            .ForMember(d => d.MembershipStatus, o => o.MapFrom((s, d) => LatestMembership(s)?.Status));

        CreateMap<CreateMemberViewModel, Member>()
            .ForMember(d => d.Address, o => o.MapFrom((s, d) => new Address
            {
                BuildingNumber = s.BuildingNumber,
                Street = s.Street,
                City = s.City
            }));

        CreateMap<Member, EditMemberViewModel>()
            .ForMember(d => d.BuildingNumber, o => o.MapFrom((s, d) => s.Address.BuildingNumber))
            .ForMember(d => d.Street, o => o.MapFrom((s, d) => s.Address.Street))
            .ForMember(d => d.City, o => o.MapFrom((s, d) => s.Address.City));

        CreateMap<EditMemberViewModel, Member>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.Name, o => o.Ignore())
            .ForMember(d => d.Address, o => o.Ignore())
            .AfterMap((s, d) =>
            {
                d.Address.BuildingNumber = s.BuildingNumber;
                d.Address.Street = s.Street;
                d.Address.City = s.City;
            });
    }

    private static Membership? LatestMembership(Member member)
    => member.Memberships.Where(ms => ms.EndDate > DateTime.Now).OrderBy(ms => ms.StartDate).FirstOrDefault()
       ?? member.Memberships.OrderByDescending(ms => ms.EndDate).FirstOrDefault();
}