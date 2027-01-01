using CleanArchitectureDemo.Application.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace CleanArchitectureDemo.Infrastructure.Implementations.Repositories;
public class Repository<TEntity> : IRepository<TEntity> where TEntity : class
{
    protected readonly DbContext Context;

    public Repository(DbContext context)
    {
        Context = context;
    }

    public async Task<TEntity?> GetAsync(int id) => await Context.Set<TEntity>().FindAsync(id);

    public async Task<TEntity?> GetAsync(Guid id) => await Context.Set<TEntity>().FindAsync(id);
    public async Task<IEnumerable<TEntity>> GetAllAsync() => await Context.Set<TEntity>().ToListAsync();


    public async Task<IEnumerable<TEntity>> FindAsync(Expression<Func<TEntity, bool>> predicate)
        => await Context.Set<TEntity>().Where(predicate).ToListAsync();


    public async Task AddAsync(TEntity entity) => await Context.Set<TEntity>().AddAsync(entity);
    public async Task AddRangeAsync(IEnumerable<TEntity> entities) => await Context.Set<TEntity>().AddRangeAsync(entities);


    public void Remove(TEntity entity) => Context.Set<TEntity>().Remove(entity);
    public void RemoveRange(IEnumerable<TEntity> entities) => Context.Set<TEntity>().RemoveRange(entities);
}
