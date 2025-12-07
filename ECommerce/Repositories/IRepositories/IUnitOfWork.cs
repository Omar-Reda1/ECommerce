using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer.Storage.Internal;

namespace ECommerce.Repositories.IRepositories
{
    public interface IUnitOfWork :IDisposable
    {
        IProductColorRepository ProductColorRepository {  get; }
        IProductRepository ProductRepository {  get; }
        IRepository<Category>  CategoryRepository { get; }
        IRepository<Brand> BrandRepository { get; }
        IRepository<ProductSubImage> ProductSubImageRepository { get; }
        IRepository<Promotion> PromotionRepository {  get; }

        Task CommitAsync(CancellationToken cancellationToken = default);

        SqlServerTransaction BeginTrans();

    }
}
