using System.Text.Json;
using Inforkom.ERP.Retail.Flyer.Application;
using Inforkom.ERP.Retail.Flyer.Domain;

namespace Inforkom.ERP.Retail.Flyer.Infrastructure;

internal sealed class CampaignStore(IClientStorage storage) : ICampaignStore
{
    private const string StorageKey = "inforkom-campaigns";
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<IReadOnlyList<Campaign>> GetAllAsync(CancellationToken cancellationToken)
    {
	   var json = await storage.GetAsync(StorageKey, cancellationToken);
	   return string.IsNullOrWhiteSpace(json) ? [] : JsonSerializer.Deserialize<List<Campaign>>(json, JsonOptions) ?? [];
    }

    public async Task<Campaign?> GetAsync(Guid id, CancellationToken cancellationToken) =>
	   (await GetAllAsync(cancellationToken)).FirstOrDefault(campaign => campaign.Id == id);

    public async Task SaveAsync(Campaign campaign, CancellationToken cancellationToken)
    {
	   var campaigns = (await GetAllAsync(cancellationToken)).ToList();
	   var index = campaigns.FindIndex(existing => existing.Id == campaign.Id);
	   if (index < 0) campaigns.Add(campaign);
	   else campaigns[index] = campaign;
	   await storage.SetAsync(StorageKey, JsonSerializer.Serialize(campaigns, JsonOptions), cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
	   var campaigns = (await GetAllAsync(cancellationToken)).Where(campaign => campaign.Id != id).ToList();
	   await storage.SetAsync(StorageKey, JsonSerializer.Serialize(campaigns, JsonOptions), cancellationToken);
    }
}
