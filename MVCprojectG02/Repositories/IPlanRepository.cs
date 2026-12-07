using MVCprojectG02.Entities;

namespace MVCprojectG02.Repositories;

public interface IPlanRepository : IGenericRepository<Plan>
{

    bool HasActiveMemberships(int planId);
}