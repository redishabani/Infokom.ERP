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
        services.AddTransient<IRequestHandler<ListCampaignsQuery, IReadOnlyList<Campaign>>, ListCampaignsHandler>();
        services.AddTransient<IRequestHandler<GetCampaignQuery, Campaign?>, GetCampaignHandler>();
        services.AddTransient<IRequestHandler<SaveCampaignCommand, Campaign>, SaveCampaignHandler>();
        services.AddTransient<IRequestHandler<DeleteCampaignCommand>, DeleteCampaignHandler>();
        services.AddTransient<IRequestHandler<PaginateCampaignQuery, IReadOnlyList<CampaignPage>>, PaginateCampaignHandler>();
        return services;
    }
}
