using System.Text.Json;
using Inforkom.ERP.Retail.Flyer.Application;
using Inforkom.ERP.Retail.Flyer.Domain;

namespace Inforkom.ERP.Retail.Flyer.Infrastructure;

internal sealed class CatalogStore(IClientStorage storage) : ICatalogStore
{
    private const string StorageKey = "inforkom-catalog";
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<IReadOnlyList<CatalogItem>> GetAllAsync(CancellationToken cancellationToken)
    {
	   var json = await storage.GetAsync(StorageKey, cancellationToken);
	   return string.IsNullOrWhiteSpace(json)
		  ? []
		  : JsonSerializer.Deserialize<List<CatalogItem>>(json, JsonOptions) ?? [];
    }

    public async Task<CatalogItem?> GetAsync(string code, CancellationToken cancellationToken) =>
	   (await GetAllAsync(cancellationToken)).FirstOrDefault(item =>
		  item.Code.Equals(CatalogCode.Normalize(code), StringComparison.OrdinalIgnoreCase));

    public async Task SaveAsync(CatalogItem item, CancellationToken cancellationToken)
    {
	   var items = (await GetAllAsync(cancellationToken)).ToList();
	   var index = items.FindIndex(existing => existing.Code.Equals(item.Code, StringComparison.OrdinalIgnoreCase));
	   if (index < 0) items.Add(item);
	   else items[index] = item;
	   await storage.SetAsync(StorageKey, JsonSerializer.Serialize(items, JsonOptions), cancellationToken);
    }

    public async Task DeleteAsync(string code, CancellationToken cancellationToken)
    {
	   var items = (await GetAllAsync(cancellationToken)).ToList();
	   items.RemoveAll(item => item.Code.Equals(code, StringComparison.OrdinalIgnoreCase));
	   await storage.SetAsync(StorageKey, JsonSerializer.Serialize(items, JsonOptions), cancellationToken);
    }
}
