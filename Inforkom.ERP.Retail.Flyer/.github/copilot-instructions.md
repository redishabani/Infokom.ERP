# GitHub Copilot Instructions — Inforkom.ERP.Retail.Flyer

## Solution \& Project Architecture

This solution is named `Inforkom.ERP.Retail.Flyer` and consists of four projects with strict boundaries:

1. **`Inforkom.ERP.Retail.Flyer.Domain`**

   * Models the domain of discourse (entities, value objects, records, structs, enums, domain rules).
   * Use **`Campaign`** as the core domain term representing a flyer (along with related domain types such as campaign sections, campaign items/offers, optional cover settings, and A4 layout/template definitions).
   * Keep domain types pure and free of MediatR, persistence, JS interop, or UI/framework dependencies.
2. **`Inforkom.ERP.Retail.Flyer.Application`**

   * Houses business logic and use-case orchestration over the domain model using **MediatR** requests and responses (`IRequest<TResponse>` / `IRequest`).
   * Defines **abstract handlers** (base/abstract `IRequestHandler<,>` classes or shared pipeline/handler abstractions) that encapsulate reusable orchestration or campaign rendering/pagination flow, to be extended concretely in `Infrastructure`.
   * Must not depend on `Infrastructure` or `BrowserApp`.
3. **`Inforkom.ERP.Retail.Flyer.Infrastructure`**

   * Provides the concrete implementations of the `Application` layer (extending abstract handlers, implementing repositories/storage/import/export/template services).
   * Exposes **Dependency Injection extension methods** (e.g., `AddInfrastructure(...)`) to encapsulate internal implementations so `BrowserApp` does not wire up concrete internal classes directly.
4. **`Inforkom.ERP.Retail.Flyer.Apps.Web.BrowserApp`**

   * Standalone Blazor WebAssembly client application.
   * **UI Component Library Constraint**: Use **exclusively `Microsoft.FluentUI` (Microsoft Fluent UI Blazor — `Microsoft.FluentUI.AspNetCore.Components` \& `Microsoft.FluentUI.AspNetCore.Components.Icons`)** for all UI components, layouts, forms, dialogs, grids, buttons, and icons. **Do NOT install, reference, or mix any other UI component libraries** (no Bootstrap, MudBlazor, Radzen, Blazorise, etc.).
   * **DTOs \& Request/Response**: Prefer reusing `Application` request/response contracts directly; create UI/client DTO models **only** when not reusable from `Application` request/response classes or when specifically shaped for browser/view/interop needs.
   * **WASM-specific concerns**: Place browser-dependent functionalities, JS interop wrappers, local browser storage (`IndexedDB`/`localStorage`), and client-side rendering/export helpers within `BrowserApp` (or behind clean abstractions registered via DI).
   * Keep Razor components focused on UI and dispatch commands/queries through `IMediator` / application contracts rather than embedding business logic in `.razor` files.

\---

## Campaign Layout \& Technical Invariants

* **Standard A4 Format**: All `Campaign` templates must target standard **A4** dimensions (`210mm × 297mm`) with deterministic page boundaries (`@page { size: A4; }`) suitable for both browser print/PDF and high-DPI image export.
* **Single-Page vs. Multi-Page with Optional Cover Page**:

  * Support both single-page A4 campaigns and **multi-page A4** campaigns when sections/items exceed a single page capacity.
  * When multi-page mode is active (or enabled on a `Campaign`), support an **optional Cover Page** as Page 1 (featuring campaign title, validity dates, store branding/banner, and optional featured/hero offers) followed by paginated A4 content pages.
* **Zero Server Storage \& Deduplicated Assets**:

  * All product images, campaign data, and generated exports execute 100% client-side in the browser.
  * Product images are indexed and resolved strictly by unique product code (`SKU` / barcode) so recurring products across campaigns never duplicate stored image binaries.

\---

## Dependency \& Coding Rules

* **Dependency Flow**:

  * `Domain` -> no project references.
  * `Application` -> references `Domain`.
  * `Infrastructure` -> references `Application` and `Domain`.
  * `BrowserApp` -> references `Application` and `Domain` (and calls `Infrastructure` DI registration extensions without exposing internal types).
* **Abstract + Concrete Handler Pattern**:

  * Put shared/base handler logic in abstract handler classes inside `Application`.
  * Subclass and implement concrete handlers inside `Infrastructure` with specific infrastructure dependencies.
* **Build \& Verification**:

  * Ensure all MediatR handlers, DI registrations, and Blazor components compile cleanly across the entire solution (`dotnet build`).

## Theme, Contrast \& Modal Interaction Rules

* **Dark Theme Integrity**: Keep the default dark theme as-is—do **not** override or tamper with the default theme configuration. Avoid placing white or bright light backgrounds behind dark-themed text/labels that reduce contrast or make labels unreadable. Use semantic/default Fluent UI colors and statuses (such as `Info`, `Warning`, `Success`, `Error` / neutral dark-surface tokens) so text and labels always remain clearly readable.
* **Stable Layout \& Modal CRUD**: Keep the page layout static on initial render without toggling inline add/edit/delete forms in and out of the page flow (no layout shifting when opening forms). Handle **Insert, Update, and Delete** workflows inside **modal dialogs / popups** (`FluentDialog`) triggered from actions within the page.

## Campaign Page Header, Item Cell & Seed Data Rules

- **A4 Page Header Split**: Each rendered A4 page header displays the **Campaign title on the left** and a **user-defined free-text Page Title on the right** (allowing flexible page headings such as product categories or custom promotional sections).
- **Campaign Item Cell Layout**: Each product cell displays on the **left** the product name/description/unit, a smaller **base price with a diagonal strikethrough**, a **prominent offer price**, and an **optional free user short text** label/stamp paired with a **clearly visible discount percentage badge**; on the **right**, it displays the product image resolved from browser storage by product code.
- **Seed / Dummy Data**: Include realistic dummy/seed data (campaigns, free-text page titles, promotional items with base & offer prices, optional free user short text labels, and sample asset entries) so the workspace and A4 flyer previews are immediately testable out of the box without blocking on manual entry.