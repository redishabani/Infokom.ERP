using System.Text;
using Inforkom.ERP.Retail.Flyer.Domain;

namespace Inforkom.ERP.Retail.Flyer.Infrastructure;

internal static class FlyerSeedData
{
    private static readonly (string Code, string Name, string Unit, decimal Price, decimal Offer, string Section, string PageTitle, string Label, string Color)[] Products =
    [
	   ("8001234500012", "San Marzano peeled tomatoes", "2 x 400 g", 2.49m, 1.79m, "Pantry", "Pantry favourites", "Italian classic", "#c94b3c"),
	   ("8001234500029", "Extra virgin olive oil", "750 ml", 8.90m, 6.49m, "Pantry", "Pantry favourites", "Harvest selection", "#77934d"),
	   ("8001234500036", "Durum wheat spaghetti", "500 g", 1.69m, 1.19m, "Pantry", "Pantry favourites", "Made in Italy", "#dfb44e"),
	   ("8001234500043", "Aged Parmigiano Reggiano", "200 g", 5.99m, 4.49m, "Deli", "Cheese counter", "24 months aged", "#d9a742"),
	   ("8001234500050", "Free-range eggs", "6 pack", 3.20m, 2.49m, "Fresh food", "Fresh every day", "Farm fresh", "#d9a94f"),
	   ("8001234500067", "Greek strained yoghurt", "500 g", 2.69m, 1.99m, "Fresh food", "Fresh every day", "Creamy & rich", "#e7e0cd"),
	   ("8001234500074", "Navel oranges", "1 kg", 3.49m, 2.49m, "Produce", "Market produce", "Sweet & juicy", "#e88a31"),
	   ("8001234500081", "Baby spinach leaves", "200 g", 2.99m, 1.99m, "Produce", "Market produce", "Ready to enjoy", "#57905d"),
	   ("8001234500098", "Arabica coffee beans", "500 g", 9.99m, 7.49m, "Pantry", "Pantry favourites", "Rich aroma", "#795440"),
	   ("8001234500104", "Dark chocolate 70%", "100 g", 2.20m, 1.49m, "Pantry", "Pantry favourites", "Intense cocoa", "#60453f"),
	   ("8001234500111", "Fresh sourdough loaf", "500 g", 4.20m, 3.20m, "Bakery", "From our bakery", "Baked today", "#ba7545"),
	   ("8001234500128", "Strawberries", "500 g", 4.99m, 3.49m, "Produce", "Market produce", "Seasonal pick", "#d94e54")
    ];

    public static IReadOnlyList<CatalogItem> CreateCatalogItems() => Products.Select(product => new CatalogItem
    {
	   Code = product.Code,
	   Name = product.Name,
	   Unit = product.Unit,
	   Price = product.Price
    }).ToArray();

    public static IReadOnlyList<ProductImageAsset> CreateProductImages() => Products.Select(product =>
    {
	   var svg = $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"360\" height=\"360\"><rect width=\"360\" height=\"360\" rx=\"36\" fill=\"#f3f0e8\"/><rect x=\"82\" y=\"58\" width=\"196\" height=\"220\" rx=\"28\" fill=\"{product.Color}\"/><rect x=\"101\" y=\"85\" width=\"158\" height=\"122\" rx=\"16\" fill=\"#fff\"/><text x=\"180\" y=\"148\" text-anchor=\"middle\" font-family=\"Arial\" font-size=\"16\">MARKET SELECT</text><text x=\"180\" y=\"240\" text-anchor=\"middle\" font-family=\"Arial\" font-size=\"14\">{product.Section.ToUpperInvariant()}</text></svg>";
	   return new ProductImageAsset(product.Code, $"{product.Code}.svg", "image/svg+xml",
		  $"data:image/svg+xml;base64,{Convert.ToBase64String(Encoding.UTF8.GetBytes(svg))}", DateTimeOffset.UtcNow);
    }).ToArray();

    public static IReadOnlyList<Campaign> CreateCampaigns()
    {
	   var today = DateOnly.FromDateTime(DateTime.Today);
	   return
	   [
		  new Campaign
		  {
			 Id = Guid.Parse("2c923a9a-27df-4e31-b047-f620a1165094"), Title = "The Good Food Edit",
			 Subtitle = "Fresh picks for the week", ValidFrom = today, ValidTo = today.AddDays(6),
			 StoreFooter = "Inforkom Market | Shop well, every day", Template = CampaignTemplates.ClassicWarm,
			 Offers = Products.Take(6).Select((product, index) => MakeOffer(product, index)).ToList()
		  },
		  new Campaign
		  {
			 Id = Guid.Parse("4ba25844-6f50-4442-9c52-6c8c0d0a76bf"), Title = "Spring Savings",
			 Subtitle = "Great value, all around", ValidFrom = today.AddDays(7), ValidTo = today.AddDays(20),
			 StoreFooter = "Inforkom Market | Prices valid while stocks last", Template = CampaignTemplates.BoldPromo,
			 MultiPage = true, ShowCover = true, CoverHeadline = "A brighter basket starts here",
			 Offers = Products.Select((product, index) => MakeOffer(product, index, index < 3)).ToList()
		  }
	   ];
    }

    private static CampaignOffer MakeOffer((string Code, string Name, string Unit, decimal Price, decimal Offer, string Section, string PageTitle, string Label, string Color) product, int order, bool featured = false) => new()
    {
	   Code = product.Code,
	   Item = new CatalogItemSnapshot(product.Code, product.Name, product.Unit, product.Price),
	   PageTitle = product.PageTitle,
	   ShortText = product.Label,
	   OfferPrice = product.Offer,
	   Section = product.Section,
	   Order = order,
	   IsFeatured = featured
    };
}
