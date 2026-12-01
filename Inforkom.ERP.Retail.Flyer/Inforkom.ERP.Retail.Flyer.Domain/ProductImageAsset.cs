namespace Inforkom.ERP.Retail.Flyer.Domain;

public sealed record ProductImageAsset(
    string ProductCode,
    string FileName,
    string ContentType,
    string ImageDataUrl,
    DateTimeOffset UpdatedAt);
