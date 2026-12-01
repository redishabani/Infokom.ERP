using Inforkom.ERP.Retail.Flyer.Application;
using Inforkom.ERP.Retail.Flyer.Domain;
using FlyerApplication = Inforkom.ERP.Retail.Flyer.Application;

namespace Inforkom.ERP.Retail.Flyer.Infrastructure;

internal sealed class SaveCampaignOfferHandlerImpl(ICampaignStore campaigns, ICatalogStore catalog) : FlyerApplication.SaveCampaignOfferHandler
{
    public override async Task<Campaign> Handle(SaveCampaignOfferCommand request, CancellationToken cancellationToken)
    {
	   var campaign = await campaigns.GetAsync(request.CampaignId, cancellationToken)
		  ?? throw new KeyNotFoundException($"Campaign {request.CampaignId} was not found.");
	   var offer = request.Offer;
	   offer.Code = CatalogCode.Normalize(offer.Code);
	   if (string.IsNullOrWhiteSpace(offer.Code) || offer.Item is null || string.IsNullOrWhiteSpace(offer.Item.Name))
	   {
		  throw new ArgumentException("A product code and name are required for an offer.", nameof(request));
	   }

	   offer.Item = offer.Item with { Code = offer.Code };
	   if (request.SaveToCatalog)
	   {
		  await catalog.SaveAsync(new CatalogItem
		  {
			 Code = offer.Code,
			 Name = offer.Item.Name.Trim(),
			 Unit = offer.Item.Unit.Trim(),
			 Price = offer.Item.Price
		  }, cancellationToken);
	   }

	   var index = campaign.Offers.FindIndex(existing => existing.Id == offer.Id);
	   if (index < 0) campaign.Offers.Add(offer);
	   else campaign.Offers[index] = offer;
	   campaign.Offers = campaign.Offers.OrderBy(item => item.Order).ToList();
	   await campaigns.SaveAsync(campaign, cancellationToken);
	   return campaign;
    }
}

internal sealed class DeleteCampaignOfferHandlerImpl(ICampaignStore campaigns) : FlyerApplication.DeleteCampaignOfferHandler
{
    public override async Task<Campaign> Handle(DeleteCampaignOfferCommand request, CancellationToken cancellationToken)
    {
	   var campaign = await campaigns.GetAsync(request.CampaignId, cancellationToken)
		  ?? throw new KeyNotFoundException($"Campaign {request.CampaignId} was not found.");
	   if (campaign.Offers.RemoveAll(offer => offer.Id == request.OfferId) == 0)
	   {
		  throw new KeyNotFoundException($"Offer {request.OfferId} was not found in campaign {request.CampaignId}.");
	   }

	   for (var index = 0; index < campaign.Offers.Count; index++) campaign.Offers[index].Order = index;
	   await campaigns.SaveAsync(campaign, cancellationToken);
	   return campaign;
    }
}
