using Inforkom.ERP.Retail.Flyer.Domain;
using Microsoft.AspNetCore.Components.Forms;

namespace Inforkom.ERP.Retail.Flyer.Apps.Web.BrowserApp.Components.Dialogs;

public sealed record CampaignDialogData(Campaign Campaign, bool IsNew);
public sealed record CatalogItemDialogData(CatalogItem Item, ProductImageAsset? Image = null);
public sealed record OfferDialogData(Guid CampaignId, CampaignOffer Offer, IReadOnlyList<CatalogItem> CatalogItems, bool IsNew);
public sealed record ImportDialogData(Func<IReadOnlyList<CampaignOffer>, bool, Task> ImportAsync);
public sealed record ConfirmationDialogData(string Message, string ConfirmLabel, Func<Task> ConfirmAsync);
public sealed record AssetUploadDialogData(string? ReplaceCode, Func<string?, IReadOnlyList<IBrowserFile>, Task> UploadAsync);
public sealed record AssetRestoreDialogData(Func<IBrowserFile, Task> RestoreAsync);
