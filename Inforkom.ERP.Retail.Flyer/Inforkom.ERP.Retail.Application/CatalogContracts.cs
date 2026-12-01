using Inforkom.ERP.Retail.Flyer.Domain;
using MediatR;

namespace Inforkom.ERP.Retail.Flyer.Application;

public sealed record ListCatalogItemsQuery : IRequest<IReadOnlyList<CatalogItem>>;
public sealed record GetCatalogItemQuery(string Code) : IRequest<CatalogItem?>;
public sealed record SaveCatalogItemCommand(CatalogItem Item) : IRequest<CatalogItem>;
public sealed record DeleteCatalogItemCommand(string Code) : IRequest;
public sealed record ListProductImagesQuery : IRequest<IReadOnlyList<ProductImageAsset>>;
public sealed record GetProductImageQuery(string Code) : IRequest<ProductImageAsset?>;
public sealed record SaveProductImageCommand(ProductImageAsset Asset) : IRequest;
public sealed record DeleteProductImageCommand(string Code) : IRequest;

public abstract class ListCatalogItemsHandler : IRequestHandler<ListCatalogItemsQuery, IReadOnlyList<CatalogItem>>
{
    public abstract Task<IReadOnlyList<CatalogItem>> Handle(ListCatalogItemsQuery request, CancellationToken cancellationToken);
}

public abstract class GetCatalogItemHandler : IRequestHandler<GetCatalogItemQuery, CatalogItem?>
{
    public abstract Task<CatalogItem?> Handle(GetCatalogItemQuery request, CancellationToken cancellationToken);
}

public abstract class SaveCatalogItemHandler : IRequestHandler<SaveCatalogItemCommand, CatalogItem>
{
    public abstract Task<CatalogItem> Handle(SaveCatalogItemCommand request, CancellationToken cancellationToken);
}

public abstract class DeleteCatalogItemHandler : IRequestHandler<DeleteCatalogItemCommand>
{
    public abstract Task Handle(DeleteCatalogItemCommand request, CancellationToken cancellationToken);
}

public abstract class ListProductImagesHandler : IRequestHandler<ListProductImagesQuery, IReadOnlyList<ProductImageAsset>>
{
    public abstract Task<IReadOnlyList<ProductImageAsset>> Handle(ListProductImagesQuery request, CancellationToken cancellationToken);
}

public abstract class GetProductImageHandler : IRequestHandler<GetProductImageQuery, ProductImageAsset?>
{
    public abstract Task<ProductImageAsset?> Handle(GetProductImageQuery request, CancellationToken cancellationToken);
}

public abstract class SaveProductImageHandler : IRequestHandler<SaveProductImageCommand>
{
    public abstract Task Handle(SaveProductImageCommand request, CancellationToken cancellationToken);
}

public abstract class DeleteProductImageHandler : IRequestHandler<DeleteProductImageCommand>
{
    public abstract Task Handle(DeleteProductImageCommand request, CancellationToken cancellationToken);
}
