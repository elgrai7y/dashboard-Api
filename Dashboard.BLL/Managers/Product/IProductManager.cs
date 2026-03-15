using Dashboard.Common;
using Dashboard.DAL;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Dashboard.BLL
{
    public interface IProductManager
    {
        Task<GeneralResult<PageResult<Product>>> GetProductsWithPaginationAsync(PaginationParameters paginationParameters, ProductFiltersParameters filtersParameters);

        Task<GeneralResult<ProductReadDto>> CreateProductAsync(ProductCreateDto productCreateDto);
        Task<GeneralResult<ProductReadDto>> DeleteProductAsync(int id);
        Task<GeneralResult<ProductReadDto>> EditProductAsync (ProductEditDto product);
       // Task<List<SelectListItem>> GetAllCategoriesListItemAsync();
        Task<GeneralResult<ProductReadDto>> GetProductByIdAsync(int id);
        Task<ProductEditDto> GetProductByIdForEditAsync(int id);
        Task<GeneralResult<IEnumerable<ProductReadDto>>> GetProductsAsync();
    }
}