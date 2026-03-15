using Dashboard.Common;
using Dashboard.DAL;
using FluentValidation;



namespace Dashboard.BLL
{
    public class ProductManager : IProductManager
    {

        public IUnitOfWork _unitOfWork;
        private readonly IValidator<ProductCreateDto> _productCreateDtoValidator;
        private readonly IErrorMapper _errorMapper;


        public ProductManager(IErrorMapper errorMapper, IUnitOfWork unitOfWork, IValidator<ProductCreateDto> productCreateDtoValidator)
        {
            _unitOfWork = unitOfWork;
            _productCreateDtoValidator = productCreateDtoValidator;
            _errorMapper = errorMapper;
        }

        public async Task<GeneralResult<IEnumerable<ProductReadDto>>> GetProductsAsync()
        {
            var query = await _unitOfWork.ProductRepository.GetProductWithCategoryAsync();
            var data = query.Select(c => new ProductReadDto
            {
                Id = c.Id,
                Title = c.Title,
                Price = c.Price,
                Count = c.Count,
                Description = c.Description,
                CategoryName = c.Category.Name,
            });


            return GeneralResult<IEnumerable<ProductReadDto>>.SuccessResult(data);

        }

        public async Task<GeneralResult<ProductReadDto>> GetProductByIdAsync(int id)
        {
            var product = await _unitOfWork.ProductRepository.GetProductByIdWithCategoryAsync(id);
            if (product == null)
            {

                return GeneralResult<ProductReadDto>.NotFound() ;
            }
            ProductReadDto productReadeDto = new ProductReadDto()
            {
                Id = product.Id,
                CategoryName = product.Category.Name,
                Title = product.Title,
                Count = product.Count,
                Description = product.Description,
                Price = product.Price,

            };


            return GeneralResult<ProductReadDto>.SuccessResult(productReadeDto);
        }
        public async Task<GeneralResult<ProductReadDto>> CreateProductAsync(ProductCreateDto productCreateDto)
        {

            var validationResult = await _productCreateDtoValidator.ValidateAsync(productCreateDto);
            if (!validationResult.IsValid)
            {
                var errors = _errorMapper.MapError(validationResult);

                return GeneralResult<ProductReadDto>.FailResult(errors);
            }

            var productCreate = new Product
            {
                Title = productCreateDto.Title,
                Description = productCreateDto.Description,
                Price = productCreateDto.Price,
                Count = productCreateDto.Count,
                CategoryId=productCreateDto.CategoryId

            };
            _unitOfWork.ProductRepository.Add(productCreate);
           await _unitOfWork.SaveAsync();
            var productRead = new ProductReadDto
            {
                Title = productCreateDto.Title,
                Description = productCreateDto.Description,
                Price = productCreateDto.Price,
                Count = productCreateDto.Count,
                

            };
            return GeneralResult<ProductReadDto>.SuccessResult(productRead);
        }
      

        public async Task<GeneralResult<ProductReadDto>> DeleteProductAsync(int id)
        {
            var product = await _unitOfWork.ProductRepository.GetProductByIdWithCategoryAsync(id);
            if (product == null)
            {
                return GeneralResult<ProductReadDto>.NotFound();
            }
            var productRead = new ProductReadDto
            {
                Title = product.Title,
                Description = product.Description,
                Price = product.Price,
                Count = product.Count,


            };
            _unitOfWork.ProductRepository.Delete(product);
           await _unitOfWork.SaveAsync();

            return GeneralResult<ProductReadDto>.SuccessResult(productRead);

        }
        public async Task<ProductEditDto> GetProductByIdForEditAsync(int id)
        {
            var product = await _unitOfWork.ProductRepository.GetProductByIdWithCategoryAsync(id);
            if (product == null)
            {

                return null;
            }
            ProductEditDto productReadeDto = new ProductEditDto()
            {
                Id = product.Id,
                Title = product.Title,
                Count = product.Count,
                Description = product.Description,
                Price = product.Price,


            };


            return productReadeDto;
        }

        public async Task<GeneralResult<ProductReadDto>> EditProductAsync(ProductEditDto product)
        {
            var newProduct = await _unitOfWork.ProductRepository.GetProductByIdWithCategoryAsync(product.Id);
            if (newProduct == null)
            {
                return GeneralResult<ProductReadDto>.NotFound();
                
            }


            newProduct.Id = product.Id;
            newProduct.Title = product.Title;
            newProduct.Count = product.Count;
            newProduct.Price = product.Price;
            newProduct.Description = product.Description;

            var productRead = new ProductReadDto
            {
                Title = product.Title,
                Description = product.Description,
                Price = product.Price,
                Count = product.Count,


            };

            await _unitOfWork.SaveAsync();
            return GeneralResult<ProductReadDto>.SuccessResult(productRead);

        }

        public async Task<GeneralResult<PageResult<Product>>> 
            GetProductsWithPaginationAsync(PaginationParameters paginationParameters, ProductFiltersParameters filtersParameters
)
        { 
        var result = await _unitOfWork.ProductRepository.GetAllProductsUsingPagination(paginationParameters, filtersParameters);
            return GeneralResult<PageResult<Product>>.SuccessResult(result);
        }
    }
}
