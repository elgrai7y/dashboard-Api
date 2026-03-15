namespace Dashboard.DAL
{
    public class UnitOfWork : IUnitOfWork
    {
        public AppDbContext _db;
        public IProductRepository ProductRepository { get; }
        public ICategoryRepository _categoryRepository { get; }
        public UnitOfWork(AppDbContext db, IProductRepository productRepository, ICategoryRepository categoryRepository)
        {
            _db = db;
            ProductRepository = productRepository;
            _categoryRepository = categoryRepository;
        }
        public async Task SaveAsync()
        {
            await _db.SaveChangesAsync();
        }

        
    }
}
