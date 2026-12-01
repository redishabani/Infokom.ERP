using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Inforkom.ERP.Retail.Flyer.Application;
using Inforkom.ERP.Retail.Flyer.Domain;

namespace Inforkom.ERP.Retail.Flyer.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddMediatR(configuration =>
            configuration.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));
        services.AddScoped<ICampaignStore, CampaignStore>();
        services.AddScoped<ICatalogStore, CatalogStore>();
        services.AddTransient<IRequestHandler<ListCampaignsQuery, IReadOnlyList<Campaign>>, ListCampaignsHandler>();
        services.AddTransient<IRequestHandler<GetCampaignQuery, Campaign?>, GetCampaignHandler>();
        services.AddTransient<IRequestHandler<SaveCampaignCommand, Campaign>, SaveCampaignHandler>();
        services.AddTransient<IRequestHandler<DeleteCampaignCommand>, DeleteCampaignHandler>();
        services.AddTransient<IRequestHandler<PaginateCampaignQuery, IReadOnlyList<CampaignPage>>, PaginateCampaignHandler>();
        services.AddTransient<IRequestHandler<ListCatalogItemsQuery, IReadOnlyList<CatalogItem>>, ListCatalogItemsHandler>();
        services.AddTransient<IRequestHandler<GetCatalogItemQuery, CatalogItem?>, GetCatalogItemHandler>();
        services.AddTransient<IRequestHandler<SaveCatalogItemCommand, CatalogItem>, SaveCatalogItemHandler>();
        services.AddTransient<IRequestHandler<DeleteCatalogItemCommand>, DeleteCatalogItemHandler>();
        services.AddTransient<IRequestHandler<ListProductImagesQuery, IReadOnlyList<ProductImageAsset>>, ListProductImagesHandler>();
        services.AddTransient<IRequestHandler<GetProductImageQuery, ProductImageAsset?>, GetProductImageHandler>();
        services.AddTransient<IRequestHandler<SaveProductImageCommand>, SaveProductImageHandler>();
        services.AddTransient<IRequestHandler<DeleteProductImageCommand>, DeleteProductImageHandler>();
        services.AddTransient<IRequestHandler<SaveCampaignOfferCommand, Campaign>, SaveCampaignOfferHandlerImpl>();
        services.AddTransient<IRequestHandler<DeleteCampaignOfferCommand, Campaign>, DeleteCampaignOfferHandlerImpl>();
        services.AddScoped<AssetArchiveService>();
        services.AddScoped<SampleDataInitializer>();
        return services;
    }
}
