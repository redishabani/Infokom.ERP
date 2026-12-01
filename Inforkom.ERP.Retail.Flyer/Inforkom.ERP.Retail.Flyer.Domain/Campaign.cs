namespace Inforkom.ERP.Retail.Flyer.Domain;

public sealed class Campaign
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = "New campaign";
    public string Subtitle { get; set; } = string.Empty;
    public DateOnly ValidFrom { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public DateOnly ValidTo { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddDays(7));
    public string StoreFooter { get; set; } = string.Empty;
    public string Template { get; set; } = CampaignTemplates.ClassicWarm;
    public bool MultiPage { get; set; }
    public bool ShowCover { get; set; }
    public string CoverHeadline { get; set; } = string.Empty;
    public string CoverBannerDataUrl { get; set; } = string.Empty;
    public List<CampaignOffer> Offers { get; set; } = [];
}

public sealed class CampaignOffer
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public string PageTitle { get; set; } = string.Empty;
    public string ShortText { get; set; } = string.Empty;
    public decimal OldPrice { get; set; }
    public decimal OfferPrice { get; set; }
    public string Section { get; set; } = "Offers";
    public int Order { get; set; }
    public bool IsFeatured { get; set; }
    public decimal DiscountPercentage => OldPrice > 0 && OfferPrice < OldPrice
        ? Math.Round((OldPrice - OfferPrice) / OldPrice * 100, MidpointRounding.AwayFromZero)
        : 0;
}

public sealed record CampaignPage(
    int Number,
    IReadOnlyList<CampaignOffer> Offers,
    bool IsCover = false,
    string PageTitle = "");

public static class CampaignTemplates
{
    public const string ClassicWarm = "Classic Warm Retail";
    public const string BoldPromo = "Bold Supermarket Promo";
    public const string ModernClean = "Modern Clean Minimal";
    public const string CompactDense = "Compact Dense A4";

    public static readonly string[] All =
        [ClassicWarm, BoldPromo, ModernClean, CompactDense];
}
