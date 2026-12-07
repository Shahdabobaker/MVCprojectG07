using MVCprojectG02.Entities;

namespace MVCprojectG02.Repositories;

public interface IGenericRepository<TEntity> where TEntity : BaseEntity
{
    IEnumerable<TEntity> GetAll();
    TEntity? GetById(int id);
    int Add(TEntity entity);
    int Update(TEntity entity);
    int Delete(TEntity entity);
}