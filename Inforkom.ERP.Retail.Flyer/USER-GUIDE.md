# Flyer Studio — User Guide

Flyer Studio helps you manage reusable products, build retail campaigns, and prepare A4 flyers for printing or image export.

## Before you start

Open the Flyer Studio app in a supported modern browser using the address provided by your administrator. The app stores campaign data, catalog records, and product images in that browser on that device. It does not upload them to a shared account or synchronize them to another browser. Use the same browser and browser profile to continue working with your saved data; clearing browser site data can remove it.

The first time you open the app in a browser, it adds sample catalog products, images, and campaigns so you can explore the workflows. You can edit or delete those sample records like your own records.

## Main areas

- **Overview** — shortcuts to Campaigns and Catalog, plus counts of locally saved records.
- **Campaigns** — create and manage campaigns, add offers, preview A4 pages, and print or export them.
- **Catalog** — manage products that can be reused in different campaigns.
- **Product assets** — manage the shared product-image library and make or restore image backups.

## Manage the Catalog

1. Open **Catalog** and choose **New catalog item**.
2. Enter a product code/SKU, product name, unit or pack size, and base price.
3. Optionally select a product image, then choose **Save item**.
4. Use the filter to find products by code or name. Choose **Edit** to update the details or image.
5. Choose **Delete** and confirm to remove a product from the Catalog.

A product code identifies the product and its shared image. Keep codes consistent when importing products or naming image files. Deleting a Catalog record does not delete its image or campaign offers that already use the product.

## Create and edit campaigns

1. Open **Campaigns** and select **New campaign**.
2. Enter a title, subtitle, valid-from and valid-to dates (`YYYY-MM-DD`), footer text, and an A4 template.
3. Choose whether the campaign can span multiple A4 pages. For a multi-page campaign, you can optionally enable a cover page, enter a cover headline, and upload a store banner.
4. Choose **Save campaign**. Select a campaign from the list to work on it; use **Edit details** to change its settings.

Campaigns contain campaign-specific offer prices and layout details. Those details do not replace the Catalog product's base price.

## Add offers to a campaign

1. In the Campaigns workspace, choose **Add offer**.
2. In **Catalog product**, select an existing product to fill in its code, name, unit, base price, and saved image. Or choose **Enter a campaign-only product** and enter those details yourself.
3. Set the offer price, section, free-text page title, and optional short offer label. The discount preview is calculated from the base price and offer price.
4. Optionally mark the offer as featured for the cover page. Featured items appear on the cover only when the campaign has a cover page enabled.
5. For a new or changed product, select **Save also to Catalog** if you want its product details retained as a reusable Catalog item. This option is useful when entering a campaign-only product that should be available later.
6. Optionally upload or replace the product image, then choose **Save offer**.

Use **Edit** to change an offer, **Move up** / **Move down** to change its position, or **Delete** to remove it from this campaign. Deleting an offer does not delete its Catalog item or shared image.

## Import offers from a spreadsheet

1. In the selected campaign, choose **Import offers**.
2. Either choose a `.csv` or `.tsv` file, or paste rows from a spreadsheet into the text area.
3. Optionally select **Save imported items not in Catalog** to add previously unknown product details to the Catalog.
4. Choose **Import offers** and review the updated offer list and preview.

The supported column order is:

```text
Code,Name,Unit,BasePrice,OfferPrice,Section,PageTitle,ShortText
```

A header row is recommended. Headers are matched by name; common alternatives such as `Category` for `Section`, `Title` for `PageTitle`, and `Label` for `ShortText` are also accepted. Without a header row, use the exact column order above. CSV fields containing commas should be quoted. Use a period for the decimal separator in prices (for example `4.99`). Rows need a product code and name; missing sections default to `Offers`.

Example:

```csv
Code,Name,Unit,BasePrice,OfferPrice,Section,PageTitle,ShortText
10045,Olive oil,750 ml,8.90,6.49,Pantry,Pantry favourites,Harvest selection
10046,"Dark chocolate, 70% cocoa",100 g,2.20,1.49,Pantry,Pantry favourites,Intense cocoa
```

## Product images and backups

Images are stored once per normalized product code and reused by the Catalog and campaigns.

- In **Catalog**, add or replace an image while creating or editing an item.
- In **Product assets**, choose **Add product images** for bulk upload. Name each file with its product code, for example `10045.png` or `10045.jpg`.
- Choose **Replace** or **Delete** beside a stored image to manage it. Deleting an image leaves the product and campaign records in place; previews show an image placeholder where the image is missing.
- Choose **Download ZIP backup** to save a backup of the image library. Use **Restore ZIP backup** to restore images; matching product codes are replaced.

Keep the ZIP backup somewhere safe. The image backup does not replace printing or exporting your campaign pages, and it does not synchronize Catalog or campaign data between browsers.

## Preview, print, and export

The **Print preview** shows the campaign's A4 page layout. Page count depends on the number of offers, selected template, and whether the campaign is multi-page or has a cover.

- **Print / Save PDF** opens the browser's print flow. Choose a PDF destination (such as **Save as PDF**) to save a PDF, or select a printer to print. Use A4 paper and enable background graphics if your browser offers that setting.
- **Export PNG** downloads each preview page as a PNG image.
- **Export JPG** downloads each preview page as a JPEG image.

Allow multiple downloads if the browser asks. Review the exported pages before distribution, especially after changing images, prices, or page settings.

## Helpful reminders

- Prices and images may be reused from the Catalog, while offer price, section, page title, short label, ordering, and featured status belong to a campaign offer.
- Campaigns, Catalog records, and images are local to the current browser profile. They are not shared with other users or devices automatically.
- Keep regular backups of your image library and use the print or image export actions to keep copies of finished flyers.
- If an image is missing, check that its product code matches the Catalog/offer code, then upload it from Catalog or Product assets.
