using System.Linq.Expressions;

namespace CleanArchitecture.Domain.Repositories;

public interface IRepository<T> where T : class
{
    IQueryable<T> GetWhere(Expression<Func<T, bool>> predicate);
    Task AddAsync(T entity, CancellationToken cancellationToken = default);
}
