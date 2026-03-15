using Dashboard.Common;
using Microsoft.EntityFrameworkCore;

namespace Dashboard.DAL
{
    public class ProductRepository : GeniricRepository<Product>, IProductRepository
    {
        public ProductRepository(AppDbContext db) : base(db)
        {
        }
        public async Task<IEnumerable<Product>> GetProductWithCategoryAsync()
        {
            return await _db.Set<Product>().Include(p => p.Category).ToListAsync();
        }
        public async Task<Product?> GetProductByIdWithCategoryAsync(int id)
        {
            return await _db.Set<Product>()
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id)!;
        }

        public async Task<PageResult<Product>> GetAllProductsUsingPagination(
            PaginationParameters? paginationParameters=null,
            ProductFiltersParameters? filtersParameters= null
            )
        {
            IQueryable<Product> query = _db.Set<Product>().AsQueryable();
             query.Include(p => p.Category);

            if (filtersParameters != null){
                query = ApplyFilters(filtersParameters, query);
}
            var totalCount = await query.CountAsync();
            var pageNumber = paginationParameters?.PageNumber ?? 1;
            var pageSize = paginationParameters?.PageSize ?? totalCount;

            pageNumber = Math.Max(1, pageNumber);
            pageSize = Math.Clamp(pageSize, 1, 50);

            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            var hasNext = pageNumber < totalPages;
            var hasPrevious = pageNumber > 1;

            var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
            var paginationMetadata = new PaginationMetaData()
            {
                TotalCount = totalCount,
                PageSize = pageSize,
                CurrentPage = pageNumber,
                TotalPages = totalPages,
                HasNext = hasNext,
                HasPrev = hasPrevious
            };
            return new PageResult<Product>
            {
                Items = items,
                MetaData = paginationMetadata
            };
        }

        private IQueryable<Product> ApplyFilters(ProductFiltersParameters filtersParameters, IQueryable<Product> query)
        {
            if (filtersParameters.MinPrice > 0)
            {
                query = query.Where(p => p.Price >= filtersParameters.MinPrice);
            }
            if (filtersParameters.MaxPrice > 0)
            {
                query = query.Where(p => p.Price <= filtersParameters.MaxPrice);
            }
            return query;

        }
    }
}
