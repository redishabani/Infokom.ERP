namespace Inforkom.ERP.Retail.Flyer.Domain;

public sealed class CatalogItem
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal Price { get; set; }
}

public sealed record CatalogItemSnapshot(string Code, string Name, string Unit, decimal Price);
