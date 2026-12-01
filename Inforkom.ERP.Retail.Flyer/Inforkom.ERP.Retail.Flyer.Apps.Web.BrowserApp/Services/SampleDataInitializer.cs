using Inforkom.ERP.Retail.Flyer.Application;
using Microsoft.JSInterop;

namespace Inforkom.ERP.Retail.Flyer.Apps.Web.BrowserApp.Services;

public sealed class SampleDataInitializer(ICampaignStore campaigns, IAssetLibrary assets, IJSRuntime js)
{
    public async Task InitializeAsync()
    {
        if (await BrowserInterop.InvokeAsync<bool>(js, "flyerCampaigns.sampleDataInitialized"))
        {
            return;
        }

        var savedCampaigns = await campaigns.GetAllAsync(CancellationToken.None);
        var sampleCampaigns = SampleData.CreateCampaigns();
        var sampleIds = sampleCampaigns.Select(campaign => campaign.Id).ToHashSet();
        var seedStore = savedCampaigns.Count == 0 || savedCampaigns.All(campaign => sampleIds.Contains(campaign.Id));
        if (seedStore)
        {
            foreach (var campaign in sampleCampaigns.Where(sample =>
                         savedCampaigns.All(saved => saved.Id != sample.Id)))
            {
                await campaigns.SaveAsync(campaign, CancellationToken.None);
            }

            foreach (var asset in SampleData.CreateAssets())
            {
                if (await assets.FindAsync(asset.ProductCode) is null)
                {
                    await assets.SaveAsync(asset);
                }
            }
        }

        await BrowserInterop.InvokeVoidAsync(js, "flyerCampaigns.markSampleDataInitialized");
    }
}
