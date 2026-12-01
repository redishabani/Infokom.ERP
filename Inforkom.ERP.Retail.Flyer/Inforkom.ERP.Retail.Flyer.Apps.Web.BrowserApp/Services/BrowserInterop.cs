using Microsoft.JSInterop;

namespace Inforkom.ERP.Retail.Flyer.Apps.Web.BrowserApp.Services;

public static class BrowserInterop
{
    public static Task<T> InvokeAsync<T>(IJSRuntime js, string identifier, params object?[] args) =>
        InvokeAsync<T>(js, identifier, CancellationToken.None, args);

    public static async Task<T> InvokeAsync<T>(
        IJSRuntime js,
        string identifier,
        CancellationToken cancellationToken,
        params object?[] args)
    {
        try
        {
            return await js.InvokeAsync<T>(identifier, cancellationToken, args);
        }
        catch (JSException exception)
        {
            throw new InvalidOperationException($"Browser operation '{identifier}' failed: {exception.Message}", exception);
        }
    }

    public static async Task InvokeVoidAsync(IJSRuntime js, string identifier, params object?[] args)
        => await InvokeVoidAsync(js, identifier, CancellationToken.None, args);

    public static async Task InvokeVoidAsync(
        IJSRuntime js,
        string identifier,
        CancellationToken cancellationToken,
        params object?[] args)
    {
        try
        {
            await js.InvokeVoidAsync(identifier, cancellationToken, args);
        }
        catch (JSException exception)
        {
            throw new InvalidOperationException($"Browser operation '{identifier}' failed: {exception.Message}", exception);
        }
    }
}
