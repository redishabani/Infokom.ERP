using System.IO.Compression;
using System.Text.Json;
using Inforkom.ERP.Retail.Flyer.Domain;

namespace Inforkom.ERP.Retail.Flyer.Infrastructure;

public sealed class AssetArchiveService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<byte[]> CreateAsync(IReadOnlyList<ProductImageAsset> assets, CancellationToken cancellationToken = default)
    {
	   await using var output = new MemoryStream();
	   using (var archive = new ZipArchive(output, ZipArchiveMode.Create, leaveOpen: true))
	   {
		  foreach (var asset in assets)
		  {
			 cancellationToken.ThrowIfCancellationRequested();
			 var entry = archive.CreateEntry($"images/{asset.ProductCode}{Path.GetExtension(asset.FileName)}", CompressionLevel.Optimal);
			 await using var stream = entry.Open();
			 var comma = asset.ImageDataUrl.IndexOf(',');
			 if (comma < 0) throw new InvalidDataException($"Image for product code {asset.ProductCode} is not a valid data URL.");
			 await stream.WriteAsync(Convert.FromBase64String(asset.ImageDataUrl[(comma + 1)..]), cancellationToken);
		  }

		  var manifest = archive.CreateEntry("assets.json", CompressionLevel.Optimal);
		  await using var manifestStream = manifest.Open();
		  var metadata = assets.Select(asset => new AssetManifestItem(asset.ProductCode, asset.FileName, asset.ContentType, asset.UpdatedAt)).ToArray();
		  await JsonSerializer.SerializeAsync(manifestStream, metadata, JsonOptions, cancellationToken);
	   }
	   return output.ToArray();
    }

    public async Task<IReadOnlyList<ProductImageAsset>> ReadAsync(Stream zipStream, CancellationToken cancellationToken = default)
    {
	   using var archive = new ZipArchive(zipStream, ZipArchiveMode.Read, leaveOpen: true);
	   var entry = archive.GetEntry("assets.json") ?? throw new InvalidDataException("This backup does not contain an assets.json manifest.");
	   await using var manifestStream = entry.Open();
	   var metadata = await JsonSerializer.DeserializeAsync<AssetManifestItem[]>(manifestStream, JsonOptions, cancellationToken)
		  ?? throw new InvalidDataException("The backup manifest is empty or invalid.");
	   var assets = new List<ProductImageAsset>(metadata.Length);
	   foreach (var item in metadata)
	   {
		  cancellationToken.ThrowIfCancellationRequested();
		  var code = new string(item.ProductCode.Where(char.IsLetterOrDigit).Select(char.ToUpperInvariant).ToArray());
		  var imageEntry = archive.GetEntry($"images/{item.ProductCode}{Path.GetExtension(item.FileName)}")
			 ?? throw new InvalidDataException($"The backup is missing the image for product code {item.ProductCode}.");
		  await using var imageStream = imageEntry.Open();
		  await using var bytes = new MemoryStream();
		  await imageStream.CopyToAsync(bytes, cancellationToken);
		  assets.Add(new ProductImageAsset(code, item.FileName, item.ContentType,
			 $"data:{item.ContentType};base64,{Convert.ToBase64String(bytes.ToArray())}", item.UpdatedAt));
	   }
	   return assets;
    }

    private sealed record AssetManifestItem(string ProductCode, string FileName, string ContentType, DateTimeOffset UpdatedAt);
}
