using Inforkom.ERP.Retail.Flyer.Domain;

namespace Inforkom.ERP.Retail.Flyer.Application;

public interface IClientStorage
{
    Task<string?> GetAsync(string key, CancellationToken cancellationToken);
    Task SetAsync(string key, string value, CancellationToken cancellationToken);
    Task RemoveAsync(string key, CancellationToken cancellationToken);
}

public interface ICatalogStore
{
    Task<IReadOnlyList<CatalogItem>> GetAllAsync(CancellationToken cancellationToken);
    Task<CatalogItem?> GetAsync(string code, CancellationToken cancellationToken);
    Task SaveAsync(CatalogItem item, CancellationToken cancellationToken);
    Task DeleteAsync(string code, CancellationToken cancellationToken);
}

public interface IProductImageStore
{
	   Task<IReadOnlyList<ProductImageAsset>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<ProductImageAsset?> GetAsync(string code, CancellationToken cancellationToken = default);
    Task SaveAsync(ProductImageAsset asset, CancellationToken cancellationToken = default);
    Task DeleteAsync(string code, CancellationToken cancellationToken = default);
}
