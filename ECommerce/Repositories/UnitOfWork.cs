
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer.Storage.Internal;

namespace ECommerce.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        public UnitOfWork(IProductColorRepository productColorRepository,
            IProductRepository productRepository,
            IRepository<Category> categoryRepository,
            IRepository<Brand> brandRepository,
            IRepository<ProductSubImage> productSubImageRepository,
            IRepository<Promotion> promotionRepository,ApplicationDbContext context)
        {
            ProductColorRepository = productColorRepository;
            ProductRepository = productRepository;
            CategoryRepository = categoryRepository;
            BrandRepository = brandRepository;
            ProductSubImageRepository = productSubImageRepository;
            PromotionRepository = promotionRepository;
            _context = context;
        }

        public IProductColorRepository ProductColorRepository { get; }

        public IProductRepository ProductRepository { get; }

        public IRepository<Category> CategoryRepository { get; }

        public IRepository<Brand> BrandRepository { get; }

        public IRepository<ProductSubImage> ProductSubImageRepository { get; }

        public IRepository<Promotion> PromotionRepository { get; }

        public void Dispose()
        {
           _context.Dispose();
        }
        public async Task CommitAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                await _context.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        public SqlServerTransaction BeginTrans()
        {
           return (SqlServerTransaction)_context.Database.BeginTransaction();
        }

    }
}
