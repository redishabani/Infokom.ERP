using Inforkom.ERP.Retail.Flyer.Application;
using Inforkom.ERP.Retail.Flyer.Domain;
using Microsoft.JSInterop;

namespace Inforkom.ERP.Retail.Flyer.Apps.Web.BrowserApp.Services;

public sealed class BrowserClientStorage(IJSRuntime js) : IClientStorage
{
    public Task<string?> GetAsync(string key, CancellationToken cancellationToken) =>
        BrowserInterop.InvokeAsync<string?>(js, "flyerStorage.get", cancellationToken, key);

    public Task SetAsync(string key, string value, CancellationToken cancellationToken) =>
        BrowserInterop.InvokeVoidAsync(js, "flyerStorage.set", cancellationToken, key, value);

    public Task RemoveAsync(string key, CancellationToken cancellationToken) =>
        BrowserInterop.InvokeVoidAsync(js, "flyerStorage.remove", cancellationToken, key);
}

public sealed class BrowserAssetLibrary(IJSRuntime js) : IProductImageStore
{
    public async Task<IReadOnlyList<ProductImageAsset>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await BrowserInterop.InvokeAsync<ProductImageAsset[]?>(js, "flyerAssets.list", cancellationToken) ?? [];

    public async Task<ProductImageAsset?> GetAsync(string code, CancellationToken cancellationToken = default) =>
        await BrowserInterop.InvokeAsync<ProductImageAsset?>(js, "flyerAssets.find", cancellationToken, NormalizeCode(code));

    public Task SaveAsync(ProductImageAsset asset, CancellationToken cancellationToken = default) =>
        BrowserInterop.InvokeVoidAsync(js, "flyerAssets.save", cancellationToken, asset with { ProductCode = NormalizeCode(asset.ProductCode) });

    public Task DeleteAsync(string code, CancellationToken cancellationToken = default) =>
        BrowserInterop.InvokeVoidAsync(js, "flyerAssets.delete", cancellationToken, NormalizeCode(code));

    private static string NormalizeCode(string code) =>
        new(code.Where(char.IsLetterOrDigit).Select(char.ToUpperInvariant).ToArray());
}
