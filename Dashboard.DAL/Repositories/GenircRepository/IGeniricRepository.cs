
using System.Linq.Expressions;

namespace Dashboard.DAL
{
    public interface IGeniricRepository<T> where T : class
    {
        void Add(T entity);
        void Delete(T entity);
        Task<IEnumerable<T>> GetAllWithExpeAsync
            (Expression<Func<T, bool>>? expression = null,
            Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
            bool isTracked = false
            );
        Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int id);

    }
}