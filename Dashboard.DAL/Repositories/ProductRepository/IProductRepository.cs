using Dashboard.Common;

namespace Dashboard.DAL
{
    public interface IProductRepository : IGeniricRepository<Product>
    {
        Task<Product?> GetProductByIdWithCategoryAsync(int id);
        Task<IEnumerable<Product>> GetProductWithCategoryAsync();
        Task<PageResult<Product>> GetAllProductsUsingPagination(
              PaginationParameters? paginationParameters,
           ProductFiltersParameters? filtersParameters
              )
       ;
    }
}