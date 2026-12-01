using Inforkom.ERP.Retail.Flyer.Application;

namespace Inforkom.ERP.Retail.Flyer.Infrastructure;

public sealed class SampleDataInitializer(ICampaignStore campaigns, ICatalogStore catalog, IProductImageStore images, IClientStorage storage)
{
    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        const string seedKey = "inforkom-sample-data-v2";
        if (await storage.GetAsync(seedKey, cancellationToken) == "true") return;

        foreach (var item in FlyerSeedData.CreateCatalogItems())
        {
            if (await catalog.GetAsync(item.Code, cancellationToken) is null)
                await catalog.SaveAsync(item, cancellationToken);
        }

        foreach (var image in FlyerSeedData.CreateProductImages())
        {
            if (await images.GetAsync(image.ProductCode, cancellationToken) is null)
                await images.SaveAsync(image, cancellationToken);
        }

        var savedCampaigns = await campaigns.GetAllAsync(cancellationToken);
        foreach (var campaign in FlyerSeedData.CreateCampaigns())
        {
            if (savedCampaigns.All(saved => saved.Id != campaign.Id))
                await campaigns.SaveAsync(campaign, cancellationToken);
        }

        await storage.SetAsync(seedKey, "true", cancellationToken);
    }
}
