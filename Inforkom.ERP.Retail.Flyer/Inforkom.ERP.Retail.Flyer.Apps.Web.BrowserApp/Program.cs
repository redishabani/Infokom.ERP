using Inforkom.ERP.Retail.Flyer.Apps.Web.BrowserApp;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.FluentUI.AspNetCore.Components;
using Inforkom.ERP.Retail.Flyer.Application;
using Inforkom.ERP.Retail.Flyer.Apps.Web.BrowserApp.Services;
using Inforkom.ERP.Retail.Flyer.Infrastructure;

internal class Program
{
	private static async global::System.Threading.Tasks.Task Main(string[] args)
	{
		var builder = WebAssemblyHostBuilder.CreateDefault(args);
		builder.RootComponents.Add<App>("#app");
		builder.RootComponents.Add<HeadOutlet>("head::after");

		builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
		builder.Services.AddFluentUIComponents();
		builder.Services.AddScoped<ICampaignStore, BrowserCampaignStore>();
		builder.Services.AddScoped<IAssetLibrary, BrowserAssetLibrary>();
		builder.Services.AddScoped<AssetArchiveService>();
		builder.Services.AddScoped<SampleDataInitializer>();
		builder.Services.AddInfrastructure();

		await builder.Build().RunAsync();
	}
}