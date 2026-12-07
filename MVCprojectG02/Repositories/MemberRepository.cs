using Microsoft.EntityFrameworkCore;
using MVCprojectG02.Contexts;
using MVCprojectG02.Entities;

namespace MVCprojectG02.Repositories;

public class MemberRepository : IMemberRepository
{
    private readonly GymDbContext _dbContext;

    public MemberRepository(GymDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public IEnumerable<Member> GetAll()
    {
        return _dbContext.Members
                         .AsNoTracking()
                         .OrderBy(m => m.Name)
                         .ToList();
    }

    public Member? GetByIdWithMemberships(int id)
    {
        return _dbContext.Members
                         .AsNoTracking()
                         .Include(m => m.Memberships)
                         .ThenInclude(ms => ms.Plan)
                         .FirstOrDefault(m => m.Id == id);
    }

    public Member? GetById(int id)
    {
        return _dbContext.Members.FirstOrDefault(m => m.Id == id);
    }

    public bool EmailExists(string email, int? excludeId = null)
    {
        return _dbContext.Members.Any(m => m.Email == email && m.Id != excludeId);
    }

    public bool PhoneExists(string phone, int? excludeId = null)
    {
        return _dbContext.Members.Any(m => m.Phone == phone && m.Id != excludeId);
    }

    public bool HasActiveMembership(int memberId)
    {
        return _dbContext.Members
                         .Where(m => m.Id == memberId)
                         .SelectMany(m => m.Memberships)
                         .Any(ms => ms.EndDate > DateTime.Now);
    }
    public IEnumerable<Member> GetMembersWithoutActiveMembership()
    {
        return _dbContext.Members
                         .AsNoTracking()
                         .Where(m => !m.Memberships.Any(ms => ms.EndDate > DateTime.Now))
                         .OrderBy(m => m.Name)
                         .ToList();
    }
    public bool Add(Member member)
    {
        _dbContext.Members.Add(member);
        return _dbContext.SaveChanges() > 0;
    }

    public bool Update(Member member)
    {
        return _dbContext.SaveChanges() > 0;
    }

    public bool Delete(int id)
    {
        var member = _dbContext.Members
                               .Include(m => m.Memberships)
                               .FirstOrDefault(m => m.Id == id);
        if (member is null)
            return false;

        _dbContext.Memberships.RemoveRange(member.Memberships);
        _dbContext.Members.Remove(member);
        return _dbContext.SaveChanges() > 0;
    }
}