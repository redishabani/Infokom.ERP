using Inforkom.ERP.Retail.Flyer.Application;
using Inforkom.ERP.Retail.Flyer.Domain;
using FlyerApplication = Inforkom.ERP.Retail.Flyer.Application;

namespace Inforkom.ERP.Retail.Flyer.Infrastructure;

internal sealed class ListCampaignsHandler(ICampaignStore store) : FlyerApplication.ListCampaignsHandler
{
    public override Task<IReadOnlyList<Campaign>> Handle(ListCampaignsQuery request, CancellationToken cancellationToken) =>
        store.GetAllAsync(cancellationToken);
}

internal sealed class GetCampaignHandler(ICampaignStore store) : FlyerApplication.GetCampaignHandler
{
    public override Task<Campaign?> Handle(GetCampaignQuery request, CancellationToken cancellationToken) =>
        store.GetAsync(request.Id, cancellationToken);
}

internal sealed class SaveCampaignHandler(ICampaignStore store) : FlyerApplication.SaveCampaignHandler
{
    public override async Task<Campaign> Handle(SaveCampaignCommand request, CancellationToken cancellationToken)
    {
        await store.SaveAsync(request.Campaign, cancellationToken);
        return request.Campaign;
    }
}

internal sealed class DeleteCampaignHandler(ICampaignStore store) : FlyerApplication.DeleteCampaignHandler
{
    public override Task Handle(DeleteCampaignCommand request, CancellationToken cancellationToken) =>
        store.DeleteAsync(request.Id, cancellationToken);
}

internal sealed class PaginateCampaignHandler : FlyerApplication.PaginateCampaignHandler
{
}
