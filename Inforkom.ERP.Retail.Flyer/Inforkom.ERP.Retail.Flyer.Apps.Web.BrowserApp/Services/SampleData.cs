using System.Text;
using Inforkom.ERP.Retail.Flyer.Domain;

namespace Inforkom.ERP.Retail.Flyer.Apps.Web.BrowserApp.Services;

public static class SampleData
{
    private static readonly (string Code, string Name, string Unit, string Section, string PageTitle,
        decimal OldPrice, decimal OfferPrice, string ShortText, string Color, string Category)[] Products =
    [
        ("8001234500012", "San Marzano peeled tomatoes", "2 x 400 g", "Pantry", "Pantry favourites", 2.49m, 1.79m, "Italian classic", "#c94b3c", "PANTRY"),
        ("8001234500029", "Extra virgin olive oil", "750 ml", "Pantry", "Pantry favourites", 8.90m, 6.49m, "Harvest selection", "#77934d", "PANTRY"),
        ("8001234500036", "Durum wheat spaghetti", "500 g", "Pantry", "Pantry favourites", 1.69m, 1.19m, "Made in Italy", "#dfb44e", "PANTRY"),
        ("8001234500043", "Aged Parmigiano Reggiano", "200 g", "Deli", "Cheese counter", 5.99m, 4.49m, "24 months aged", "#d9a742", "DELI"),
        ("8001234500050", "Free-range eggs", "6 pack", "Fresh food", "Fresh every day", 3.20m, 2.49m, "Farm fresh", "#d9a94f", "FRESH"),
        ("8001234500067", "Greek strained yoghurt", "500 g", "Fresh food", "Fresh every day", 2.69m, 1.99m, "Creamy & rich", "#e7e0cd", "FRESH"),
        ("8001234500074", "Navel oranges", "1 kg", "Fruit & vegetables", "Market produce", 3.49m, 2.49m, "Sweet & juicy", "#e88a31", "MARKET"),
        ("8001234500081", "Baby spinach leaves", "200 g", "Fruit & vegetables", "Market produce", 2.99m, 1.99m, "Ready to enjoy", "#57905d", "MARKET"),
        ("8001234500098", "Arabica coffee beans", "500 g", "Pantry", "Pantry favourites", 9.99m, 7.49m, "Rich aroma", "#795440", "PANTRY"),
        ("8001234500104", "Dark chocolate 70%", "100 g", "Pantry", "Pantry favourites", 2.20m, 1.49m, "Intense cocoa", "#60453f", "PANTRY"),
        ("8001234500111", "Fresh sourdough loaf", "500 g", "Bakery", "From our bakery", 4.20m, 3.20m, "Baked today", "#ba7545", "BAKERY"),
        ("8001234500128", "Strawberries", "500 g", "Fruit & vegetables", "Market produce", 4.99m, 3.49m, "Seasonal pick", "#d94e54", "MARKET"),
        ("8001234500135", "Sparkling mineral water", "6 x 1.5 L", "Drinks", "Drinks for less", 5.40m, 3.99m, "Naturally sparkling", "#559bb4", "DRINKS"),
        ("8001234500142", "Laundry detergent", "28 washes", "Home care", "Everyday essentials", 9.50m, 6.99m, "Powerful clean", "#5572a0", "HOME")
    ];

    public static IReadOnlyList<Campaign> CreateCampaigns()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        return
        [
            new Campaign
            {
                Id = Guid.Parse("2c923a9a-27df-4e31-b047-f620a1165094"),
                Title = "The Good Food Edit",
                Subtitle = "Fresh picks for the week",
                ValidFrom = today,
                ValidTo = today.AddDays(6),
                StoreFooter = "Inforkom Market  |  Shop well, every day",
                Template = CampaignTemplates.ClassicWarm,
                MultiPage = false,
                Offers = Products.Take(6).Select((product, index) => CreateOffer(product, index)).ToList()
            },
            new Campaign
            {
                Id = Guid.Parse("4ba25844-6f50-4442-9c52-6c8c0d0a76bf"),
                Title = "Spring Savings",
                Subtitle = "Great value, all around",
                ValidFrom = today.AddDays(7),
                ValidTo = today.AddDays(20),
                StoreFooter = "Inforkom Market  |  Prices valid while stocks last",
                Template = CampaignTemplates.BoldPromo,
                MultiPage = true,
                ShowCover = true,
                CoverHeadline = "A brighter basket starts here",
                Offers = Products.Select((product, index) => CreateOffer(product, index, featured: index < 3)).ToList()
            }
        ];
    }

    public static IReadOnlyList<ProductAsset> CreateAssets() =>
        Products.Select(product =>
        {
            var svg = $"""
                <svg xmlns="http://www.w3.org/2000/svg" width="360" height="360" viewBox="0 0 360 360">
                  <rect width="360" height="360" rx="36" fill="#f3f0e8"/>
                  <ellipse cx="180" cy="292" rx="104" ry="20" fill="#d9d3c7"/>
                  <rect x="82" y="58" width="196" height="220" rx="28" fill="{product.Color}"/>
                  <rect x="101" y="85" width="158" height="122" rx="16" fill="#ffffff" fill-opacity=".92"/>
                  <circle cx="180" cy="140" r="32" fill="{product.Color}" fill-opacity=".2"/>
                  <text x="180" y="148" text-anchor="middle" font-family="Arial,sans-serif" font-size="16" font-weight="700" fill="#29313a">{product.Category}</text>
                  <text x="180" y="232" text-anchor="middle" font-family="Arial,sans-serif" font-size="15" font-weight="700" fill="#ffffff">MARKET SELECT</text>
                </svg>
                """;
            return new ProductAsset(
                product.Code,
                $"{product.Code}.svg",
                "image/svg+xml",
                $"data:image/svg+xml;base64,{Convert.ToBase64String(Encoding.UTF8.GetBytes(svg))}",
                DateTimeOffset.UtcNow);
        }).ToArray();

    private static CampaignOffer CreateOffer(
        (string Code, string Name, string Unit, string Section, string PageTitle,
            decimal OldPrice, decimal OfferPrice, string ShortText, string Color, string Category) product,
        int index,
        bool featured = false) =>
        new()
        {
            Code = product.Code,
            Name = product.Name,
            Unit = product.Unit,
            Section = product.Section,
            PageTitle = product.PageTitle,
            OldPrice = product.OldPrice,
            OfferPrice = product.OfferPrice,
            ShortText = product.ShortText,
            Order = index,
            IsFeatured = featured
        };
}
