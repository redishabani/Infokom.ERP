using System.IO.Compression;
using System.Text.Json;
using Inforkom.ERP.Retail.Flyer.Application;
using Inforkom.ERP.Retail.Flyer.Domain;
using Microsoft.JSInterop;

namespace Inforkom.ERP.Retail.Flyer.Apps.Web.BrowserApp.Services;

public sealed record ProductAsset(string ProductCode, string FileName, string ContentType, string ImageDataUrl, DateTimeOffset UpdatedAt);

public interface IAssetLibrary
{
    Task<IReadOnlyList<ProductAsset>> ListAsync();
    Task<ProductAsset?> FindAsync(string productCode);
    Task SaveAsync(ProductAsset asset);
    Task DeleteAsync(string productCode);
}

public sealed class BrowserAssetLibrary(IJSRuntime js) : IAssetLibrary
{
    public async Task<IReadOnlyList<ProductAsset>> ListAsync() =>
        await BrowserInterop.InvokeAsync<ProductAsset[]?>(js, "flyerAssets.list") ?? [];

    public async Task<ProductAsset?> FindAsync(string productCode) =>
        await BrowserInterop.InvokeAsync<ProductAsset?>(js, "flyerAssets.find", NormalizeCode(productCode));

    public Task SaveAsync(ProductAsset asset) =>
        BrowserInterop.InvokeVoidAsync(js, "flyerAssets.save", asset with { ProductCode = NormalizeCode(asset.ProductCode) });

    public Task DeleteAsync(string productCode) =>
        BrowserInterop.InvokeVoidAsync(js, "flyerAssets.delete", NormalizeCode(productCode));

    public static string NormalizeCode(string productCode) =>
        new(productCode.Where(char.IsLetterOrDigit).Select(char.ToUpperInvariant).ToArray());
}

public sealed class BrowserCampaignStore(IJSRuntime js) : ICampaignStore
{
    public async Task<IReadOnlyList<Campaign>> GetAllAsync(CancellationToken cancellationToken) =>
        await BrowserInterop.InvokeAsync<Campaign[]?>(js, "flyerCampaigns.list", cancellationToken) ?? [];

    public async Task<Campaign?> GetAsync(Guid id, CancellationToken cancellationToken) =>
        await BrowserInterop.InvokeAsync<Campaign?>(js, "flyerCampaigns.get", cancellationToken, id.ToString());

    public Task SaveAsync(Campaign campaign, CancellationToken cancellationToken) =>
        BrowserInterop.InvokeVoidAsync(js, "flyerCampaigns.save", cancellationToken, campaign);

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken) =>
        BrowserInterop.InvokeVoidAsync(js, "flyerCampaigns.delete", cancellationToken, id.ToString());
}

public sealed class AssetArchiveService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<byte[]> CreateAsync(IReadOnlyList<ProductAsset> assets, CancellationToken cancellationToken = default)
    {
        await using var output = new MemoryStream();
        using (var archive = new ZipArchive(output, ZipArchiveMode.Create, leaveOpen: true))
        {
            foreach (var asset in assets)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var extension = Path.GetExtension(asset.FileName);
                var entry = archive.CreateEntry($"images/{asset.ProductCode}{extension}", CompressionLevel.Optimal);
                await using var imageStream = entry.Open();
                var comma = asset.ImageDataUrl.IndexOf(',');
                if (comma < 0)
                {
                    throw new InvalidDataException($"Image for product code {asset.ProductCode} is not a valid data URL.");
                }

                var bytes = Convert.FromBase64String(asset.ImageDataUrl[(comma + 1)..]);
                await imageStream.WriteAsync(bytes, cancellationToken);
            }

            var manifest = archive.CreateEntry("assets.json", CompressionLevel.Optimal);
            await using var manifestStream = manifest.Open();
            var metadata = assets.Select(asset => new AssetManifestItem(
                asset.ProductCode, asset.FileName, asset.ContentType, asset.UpdatedAt)).ToArray();
            await JsonSerializer.SerializeAsync(manifestStream, metadata, JsonOptions, cancellationToken);
        }

        return output.ToArray();
    }

    public async Task<IReadOnlyList<ProductAsset>> ReadAsync(Stream zipStream, CancellationToken cancellationToken = default)
    {
        using var archive = new ZipArchive(zipStream, ZipArchiveMode.Read, leaveOpen: true);
        var manifestEntry = archive.GetEntry("assets.json")
            ?? throw new InvalidDataException("This backup does not contain an assets.json manifest.");
        await using var manifestStream = manifestEntry.Open();
        var metadata = await JsonSerializer.DeserializeAsync<AssetManifestItem[]>(manifestStream, JsonOptions, cancellationToken)
            ?? throw new InvalidDataException("The backup manifest is empty or invalid.");

        var assets = new List<ProductAsset>(metadata.Length);
        foreach (var item in metadata)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var entry = archive.GetEntry($"images/{item.ProductCode}{Path.GetExtension(item.FileName)}")
                ?? throw new InvalidDataException($"The backup is missing the image for product code {item.ProductCode}.");
            await using var imageStream = entry.Open();
            await using var bytes = new MemoryStream();
            await imageStream.CopyToAsync(bytes, cancellationToken);
            assets.Add(new ProductAsset(
                BrowserAssetLibrary.NormalizeCode(item.ProductCode),
                item.FileName,
                item.ContentType,
                $"data:{item.ContentType};base64,{Convert.ToBase64String(bytes.ToArray())}",
                item.UpdatedAt));
        }

        return assets;
    }

    private sealed record AssetManifestItem(string ProductCode, string FileName, string ContentType, DateTimeOffset UpdatedAt);
}
