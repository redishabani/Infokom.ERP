# GitHub Copilot Instructions — Inforkom.ERP.Retail.Flyer

## Solution & Project Architecture

This solution is named `Inforkom.ERP.Retail.Flyer` and consists of four projects with strict boundaries:

1. **`Inforkom.ERP.Retail.Flyer.Domain`**
   - Models the domain of discourse (entities, value objects, records, structs, enums, domain rules).
   - Model concepts according to their own independent lifetimes and boundaries (e.g., standalone catalog products/assets vs. `Campaign` and campaign-scoped offers/pages/cover settings).
   - Keep domain types pure and free of MediatR, persistence, JS interop, or UI/framework dependencies.

2. **`Inforkom.ERP.Retail.Flyer.Application`**
   - Houses business logic and use-case orchestration over the domain model using **MediatR** requests and responses (`IRequest<TResponse>` / `IRequest`).
   - Defines **abstract handlers** (base/abstract `IRequestHandler<,>` classes or shared pipeline/handler abstractions) that encapsulate reusable orchestration flow, to be extended concretely in `Infrastructure`.
   - Keep separate bounded workflows (such as Catalog management vs. `Campaign` management) cleanly separated rather than tangled together.
   - Must not depend on `Infrastructure` or `BrowserApp`.

3. **`Inforkom.ERP.Retail.Flyer.Infrastructure`**
   - Provides the concrete implementations of the `Application` layer (extending abstract handlers, implementing client storage, import/export, and template/pagination services).
   - Exposes **Dependency Injection extension methods** (e.g., `AddInfrastructure(...)`) to encapsulate internal implementations so `BrowserApp` does not wire up concrete internal classes directly.

4. **`Inforkom.ERP.Retail.Flyer.Apps.Web.BrowserApp`**
   - Standalone Blazor WebAssembly client application.
   - **UI Component Library Constraint**: Use **exclusively `Microsoft.FluentUI` (Microsoft Fluent UI Blazor)** for all UI components, layouts, forms, dialogs, grids, toolbars, and icons. Do **not** install or use any other UI libraries.
   - **Fluent UI Dialog Pattern**: Never toggle dialogs with `@bind-Hidden` or inline conditional layout shifts. Implement modal dialog components inheriting from `FluentDialogInstance` (overriding `OnInitializeDialog` and `OnActionClickedAsync`, closing/canceling via `DialogInstance.CloseAsync(...)` / `DialogInstance.CancelAsync()`), and open them from pages via injected `IDialogService.ShowDialogAsync<TDialog>(...)`.
   - **Granular Modularity**: Keep `.razor` pages lean and modular. Split dialogs (`CampaignDialog`, `OfferDialog`, `ImportDialog`, `CatalogItemDialog`, confirmation dialogs, etc.) and distinct UI sections/renderers into dedicated, focused Razor components instead of cramming everything into a single large page file.
   - **DTOs & WASM Concerns**: Reuse `Application` request/response contracts directly whenever possible; create client DTOs only when not reusable from `Application` or when shaped specifically for browser/view/interop needs. Place browser-dependent interop/storage helpers in `BrowserApp` (or behind clean abstractions).

---

## Layout, Data & Interaction Invariants

- **Standard A4 & Multi-Page Cover**: All `Campaign` templates target A4 (`210mm × 297mm`) with `@page { size: A4; }`, supporting single-page and multi-page pagination with an optional Cover Page on multi-page campaigns.
- **Page Header & Item Cell**: Each A4 page header shows the Campaign title on the left and a free user-defined Page Title on the right. Each item cell shows name/description/unit, strikethrough base price, prominent offer price, optional free user short text, and discount percentage on the left, with the product image resolved by code on the right.
- **Deduplicated Client Storage**: Product images are keyed by unique product code (`SKU`/barcode) without binary duplication across campaigns or catalog entries.
- **Dark Theme & Static Layout**: Preserve the default dark theme without overriding it, keep labels readable with high contrast and standard semantic statuses (`Info`, `Warning`, `Success`, `Error`), and keep page layouts static without inline CRUD shifts.

---

## Dependency & Verification Rules

- `Domain` -> no project references.
- `Application` -> references `Domain`.
- `Infrastructure` -> references `Application` and `Domain`.
- `BrowserApp` -> references `Application` and `Domain` (calling `Infrastructure` DI extension methods).
- Ensure `dotnet build` succeeds with zero errors after changes.