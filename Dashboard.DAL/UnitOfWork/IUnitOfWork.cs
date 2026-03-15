using Dashboard.DAL;

namespace Dashboard.DAL
{
    public interface IUnitOfWork
    {
        public IProductRepository ProductRepository  { get; }
        public ICategoryRepository _categoryRepository  { get; }
        Task SaveAsync();
    }
}