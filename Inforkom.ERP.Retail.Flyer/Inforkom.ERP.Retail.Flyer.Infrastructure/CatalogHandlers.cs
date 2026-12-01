using Inforkom.ERP.Retail.Flyer.Application;
using Inforkom.ERP.Retail.Flyer.Domain;
using FlyerApplication = Inforkom.ERP.Retail.Flyer.Application;

namespace Inforkom.ERP.Retail.Flyer.Infrastructure;

internal sealed class ListCatalogItemsHandler(ICatalogStore store) : FlyerApplication.ListCatalogItemsHandler
{
    public override Task<IReadOnlyList<CatalogItem>> Handle(ListCatalogItemsQuery request, CancellationToken cancellationToken) =>
	   store.GetAllAsync(cancellationToken);
}

internal sealed class GetCatalogItemHandler(ICatalogStore store) : FlyerApplication.GetCatalogItemHandler
{
    public override Task<CatalogItem?> Handle(GetCatalogItemQuery request, CancellationToken cancellationToken) =>
	   store.GetAsync(request.Code, cancellationToken);
}

internal sealed class SaveCatalogItemHandler(ICatalogStore store) : FlyerApplication.SaveCatalogItemHandler
{
    public override async Task<CatalogItem> Handle(SaveCatalogItemCommand request, CancellationToken cancellationToken)
    {
	   var item = CatalogItemExtensions.WithCode(request.Item, CatalogCode.Normalize(request.Item.Code));
	   if (string.IsNullOrWhiteSpace(item.Code) || string.IsNullOrWhiteSpace(item.Name))
	   {
		  throw new ArgumentException("A product code and name are required.", nameof(request));
	   }

	   await store.SaveAsync(item, cancellationToken);
	   return item;
    }
}

internal sealed class DeleteCatalogItemHandler(ICatalogStore store) : FlyerApplication.DeleteCatalogItemHandler
{
    public override Task Handle(DeleteCatalogItemCommand request, CancellationToken cancellationToken) =>
	   store.DeleteAsync(CatalogCode.Normalize(request.Code), cancellationToken);
}

internal sealed class ListProductImagesHandler(IProductImageStore store) : FlyerApplication.ListProductImagesHandler
{
    public override Task<IReadOnlyList<ProductImageAsset>> Handle(ListProductImagesQuery request, CancellationToken cancellationToken) =>
	   store.GetAllAsync(cancellationToken);
}

internal sealed class GetProductImageHandler(IProductImageStore store) : FlyerApplication.GetProductImageHandler
{
    public override Task<ProductImageAsset?> Handle(GetProductImageQuery request, CancellationToken cancellationToken) =>
	   store.GetAsync(CatalogCode.Normalize(request.Code), cancellationToken);
}

internal sealed class SaveProductImageHandler(IProductImageStore store) : FlyerApplication.SaveProductImageHandler
{
    public override Task Handle(SaveProductImageCommand request, CancellationToken cancellationToken)
    {
	   if (!request.Asset.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
	   {
		  throw new ArgumentException("The product image must have an image content type.", nameof(request));
	   }

	   return store.SaveAsync(request.Asset with { ProductCode = CatalogCode.Normalize(request.Asset.ProductCode) }, cancellationToken);
    }
}

internal sealed class DeleteProductImageHandler(IProductImageStore store) : FlyerApplication.DeleteProductImageHandler
{
    public override Task Handle(DeleteProductImageCommand request, CancellationToken cancellationToken) =>
	   store.DeleteAsync(CatalogCode.Normalize(request.Code), cancellationToken);
}

internal static class CatalogCode
{
    public static string Normalize(string code) => new(code.Where(char.IsLetterOrDigit).Select(char.ToUpperInvariant).ToArray());
}

internal static class CatalogItemExtensions
{
	   public static CatalogItem WithCode(CatalogItem item, string code) => new()
    {
	   Code = code,
	   Name = item.Name.Trim(),
	   Unit = item.Unit.Trim(),
	   Price = item.Price
    };
}
