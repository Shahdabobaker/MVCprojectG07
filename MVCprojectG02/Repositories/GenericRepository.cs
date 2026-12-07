using Microsoft.EntityFrameworkCore;
using MVCprojectG02.Contexts;
using MVCprojectG02.Entities;

namespace MVCprojectG02.Repositories;

public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity
{
    protected readonly GymDbContext _dbContext;

    public GenericRepository(GymDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public IEnumerable<TEntity> GetAll()
    {
        return _dbContext.Set<TEntity>().AsNoTracking().ToList();
    }

    public TEntity? GetById(int id)
    {
        return _dbContext.Set<TEntity>().Find(id);
    }

    public int Add(TEntity entity)
    {
        _dbContext.Set<TEntity>().Add(entity);
        return _dbContext.SaveChanges();
    }

    public int Update(TEntity entity)
    {
        _dbContext.Set<TEntity>().Update(entity);
        return _dbContext.SaveChanges();
    }

    public int Delete(TEntity entity)
    {
        _dbContext.Set<TEntity>().Remove(entity);
        return _dbContext.SaveChanges();
    }
}