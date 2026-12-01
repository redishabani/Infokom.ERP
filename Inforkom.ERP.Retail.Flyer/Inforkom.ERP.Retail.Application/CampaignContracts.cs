using Inforkom.ERP.Retail.Flyer.Domain;
using MediatR;

namespace Inforkom.ERP.Retail.Flyer.Application;

public interface ICampaignStore
{
    Task<IReadOnlyList<Campaign>> GetAllAsync(CancellationToken cancellationToken);
    Task<Campaign?> GetAsync(Guid id, CancellationToken cancellationToken);
    Task SaveAsync(Campaign campaign, CancellationToken cancellationToken);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
}

public sealed record ListCampaignsQuery : IRequest<IReadOnlyList<Campaign>>;
public sealed record GetCampaignQuery(Guid Id) : IRequest<Campaign?>;
public sealed record SaveCampaignCommand(Campaign Campaign) : IRequest<Campaign>;
public sealed record DeleteCampaignCommand(Guid Id) : IRequest;
public sealed record PaginateCampaignQuery(Campaign Campaign, int ItemsPerPage = 8) : IRequest<IReadOnlyList<CampaignPage>>;
public sealed record SaveCampaignOfferCommand(Guid CampaignId, CampaignOffer Offer, bool SaveToCatalog = false) : IRequest<Campaign>;
public sealed record DeleteCampaignOfferCommand(Guid CampaignId, Guid OfferId) : IRequest<Campaign>;

public abstract class ListCampaignsHandler : IRequestHandler<ListCampaignsQuery, IReadOnlyList<Campaign>>
{
    public abstract Task<IReadOnlyList<Campaign>> Handle(ListCampaignsQuery request, CancellationToken cancellationToken);
}

public abstract class SaveCampaignOfferHandler : IRequestHandler<SaveCampaignOfferCommand, Campaign>
{
    public abstract Task<Campaign> Handle(SaveCampaignOfferCommand request, CancellationToken cancellationToken);
}

public abstract class DeleteCampaignOfferHandler : IRequestHandler<DeleteCampaignOfferCommand, Campaign>
{
    public abstract Task<Campaign> Handle(DeleteCampaignOfferCommand request, CancellationToken cancellationToken);
}

public abstract class GetCampaignHandler : IRequestHandler<GetCampaignQuery, Campaign?>
{
    public abstract Task<Campaign?> Handle(GetCampaignQuery request, CancellationToken cancellationToken);
}

public abstract class SaveCampaignHandler : IRequestHandler<SaveCampaignCommand, Campaign>
{
    public abstract Task<Campaign> Handle(SaveCampaignCommand request, CancellationToken cancellationToken);
}

public abstract class DeleteCampaignHandler : IRequestHandler<DeleteCampaignCommand>
{
    public abstract Task Handle(DeleteCampaignCommand request, CancellationToken cancellationToken);
}

public abstract class PaginateCampaignHandler : IRequestHandler<PaginateCampaignQuery, IReadOnlyList<CampaignPage>>
{
    public virtual Task<IReadOnlyList<CampaignPage>> Handle(PaginateCampaignQuery request, CancellationToken cancellationToken)
    {
        if (request.ItemsPerPage < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(request.ItemsPerPage), "A campaign page must contain at least one offer.");
        }

        var pages = new List<CampaignPage>();
        var pageNumber = 1;
        if (request.Campaign.MultiPage && request.Campaign.ShowCover)
        {
            pages.Add(new CampaignPage(pageNumber++, [], true));
        }

        var offers = request.Campaign.Offers.OrderBy(offer => offer.Order).ToArray();
        for (var index = 0; index < offers.Length; index += request.ItemsPerPage)
        {
            var pageOffers = offers.Skip(index).Take(request.ItemsPerPage).ToArray();
            var pageTitle = pageOffers
                .Select(offer => offer.PageTitle)
                .FirstOrDefault(title => !string.IsNullOrWhiteSpace(title))
                ?? (string.IsNullOrWhiteSpace(pageOffers[0].Section) ? "Offers" : pageOffers[0].Section);
            pages.Add(new CampaignPage(pageNumber++, pageOffers, PageTitle: pageTitle));
        }

        if (offers.Length == 0)
        {
            pages.Add(new CampaignPage(pageNumber, []));
        }

        return Task.FromResult<IReadOnlyList<CampaignPage>>(pages);
    }
}
