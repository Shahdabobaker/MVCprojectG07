using MVCprojectG02.Entities;

namespace MVCprojectG02.Repositories;

public interface IMemberRepository
{
    IEnumerable<Member> GetAll();
    Member? GetByIdWithMemberships(int id);
    Member? GetById(int id);
    bool EmailExists(string email, int? excludeId = null);
    bool PhoneExists(string phone, int? excludeId = null);
    bool HasActiveMembership(int memberId);
    IEnumerable<Member> GetMembersWithoutActiveMembership();
    bool Add(Member member);
    bool Update(Member member);
    bool Delete(int id);
}