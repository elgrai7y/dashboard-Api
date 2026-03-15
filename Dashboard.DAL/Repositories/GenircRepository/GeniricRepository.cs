using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;


namespace Dashboard.DAL
{
    public class GeniricRepository<T> : IGeniricRepository<T> where T : class

    {
        protected readonly AppDbContext _db;

        public GeniricRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<T>> GetAllWithExpeAsync
            (Expression<Func<T,bool>>? expression=null,
            Func<IQueryable<T>,IOrderedQueryable<T>>? orderBy=null,
            bool isTracked=false
            )
        {
            IQueryable<T> query = _db.Set<T>();
            if(expression!=null)
            {
                query = query.Where(expression);
            }
            if (orderBy != null)
            {
                query = orderBy(query);
            }
            if (isTracked == false)
            {
                query = query.AsNoTracking();
            }



            return await query.ToListAsync();
        }
        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _db.Set<T>().AsNoTracking().ToListAsync();
        }


        public async Task<T?> GetByIdAsync(int id)
        {
            return await _db.Set<T>().FindAsync(id)!;
        }

        public void Add(T entity)
        {
            _db.Set<T>().Add(entity);
        }
        public void Delete(T entity)
        {
            _db.Set<T>().Remove(entity);
        }

        public Task<IEnumerable<T>> GetAll()
        {
            throw new NotImplementedException();
        }


    }
}
