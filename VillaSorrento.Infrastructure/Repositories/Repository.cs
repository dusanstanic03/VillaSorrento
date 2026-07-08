using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using VillaSorrento.Domain.Repositories;

namespace VillaSorrento.Infrastructure.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    protected readonly VillaSorrentoContext Context;
    protected readonly DbSet<T> DbSet;

    public Repository(VillaSorrentoContext context)
    {
        Context = context;
        DbSet = context.Set<T>();
    }

    public IEnumerable<T> GetAll() => DbSet.ToList();

    public IEnumerable<T> Find(Expression<Func<T, bool>> predicate) => DbSet.Where(predicate).ToList();

    public T? GetById(params object[] keyValues) => DbSet.Find(keyValues);

    public void Add(T entity) => DbSet.Add(entity);

    public void Update(T entity) => DbSet.Update(entity);

    public virtual void Remove(T entity) => DbSet.Remove(entity);
}
