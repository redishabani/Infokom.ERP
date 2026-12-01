(() => {
    const databaseName = "inforkom-flyer";
    const storeName = "product-assets";

    function openDatabase() {
        return new Promise((resolve, reject) => {
            const request = indexedDB.open(databaseName, 1);
            request.onupgradeneeded = () => {
                if (!request.result.objectStoreNames.contains(storeName)) {
                    request.result.createObjectStore(storeName, { keyPath: "productCode" });
                }
            };
            request.onsuccess = () => resolve(request.result);
            request.onerror = () => reject(request.error);
        });
    }

    function migrateCampaigns(value) {
        const campaigns = JSON.parse(value || "[]");
        let changed = false;
        for (const campaign of campaigns) {
            for (const offer of campaign.offers || []) {
                if (!offer.item && offer.name) {
                    offer.item = { code: offer.code, name: offer.name, unit: offer.unit || "", price: offer.oldPrice || 0 };
                    changed = true;
                }
                if ("name" in offer || "unit" in offer || "oldPrice" in offer) {
                    delete offer.name;
                    delete offer.unit;
                    delete offer.oldPrice;
                    changed = true;
                }
            }
        }
        return { campaigns, changed };
    }

    window.flyerStorage = {
        get: key => {
            const value = localStorage.getItem(key);
            if (key !== "inforkom-campaigns" || value === null) return value;
            const migrated = migrateCampaigns(value);
            if (migrated.changed) localStorage.setItem(key, JSON.stringify(migrated.campaigns));
            return JSON.stringify(migrated.campaigns);
        },
        set: (key, value) => localStorage.setItem(key, value),
        remove: key => localStorage.removeItem(key)
    };

    async function withStore(mode, action) {
        const database = await openDatabase();
        return new Promise((resolve, reject) => {
            const transaction = database.transaction(storeName, mode);
            const request = action(transaction.objectStore(storeName));
            let result;
            request.onsuccess = () => { result = request.result; };
            request.onerror = () => reject(request.error);
            transaction.onabort = () => {
                database.close();
                reject(transaction.error);
            };
            transaction.oncomplete = () => {
                database.close();
                resolve(result);
            };
        });
    }

    function normalize(code) {
        return String(code).replace(/[^a-z0-9]/gi, "").toUpperCase();
    }

    window.flyerAssets = {
        list: () => withStore("readonly", store => store.getAll()),
        find: code => withStore("readonly", store => store.get(normalize(code))),
        save: asset => {
            asset.productCode = normalize(asset.productCode);
            return withStore("readwrite", store => store.put(asset));
        },
        delete: code => withStore("readwrite", store => store.delete(normalize(code)))
    };

    window.flyerCampaigns = {
        sampleDataInitialized: () => localStorage.getItem("inforkom-sample-data-v1") === "true",
        markSampleDataInitialized: () => localStorage.setItem("inforkom-sample-data-v1", "true"),
        list: () => JSON.parse(localStorage.getItem("inforkom-campaigns") || "[]"),
        get: id => JSON.parse(localStorage.getItem("inforkom-campaigns") || "[]").find(item => item.id === id) || null,
        save: campaign => {
            const campaigns = JSON.parse(localStorage.getItem("inforkom-campaigns") || "[]");
            const index = campaigns.findIndex(item => item.id === campaign.id);
            if (index < 0) campaigns.push(campaign);
            else campaigns[index] = campaign;
            localStorage.setItem("inforkom-campaigns", JSON.stringify(campaigns));
        },
        delete: id => localStorage.setItem("inforkom-campaigns",
            JSON.stringify(JSON.parse(localStorage.getItem("inforkom-campaigns") || "[]").filter(item => item.id !== id)))
    };

    function downloadBlob(filename, blob) {
        const link = document.createElement("a");
        link.href = URL.createObjectURL(blob);
        link.download = filename;
        link.click();
        setTimeout(() => URL.revokeObjectURL(link.href), 1000);
    }

    async function makeImageExportSafe(image) {
        const source = image.currentSrc || image.src;
        if (!source) throw new Error("Image has no source.");

        const response = await fetch(source, { mode: "cors", credentials: "same-origin" });
        if (!response.ok) throw new Error(`Image request failed with status ${response.status}.`);
        const blob = await response.blob();
        if (!blob.type.startsWith("image/")) throw new Error("Image source is not an image.");

        let bitmap;
        let drawable;
        let objectUrl;
        try {
            if (typeof createImageBitmap === "function") {
                try {
                    bitmap = await createImageBitmap(blob);
                    drawable = bitmap;
                } catch {
                    // Some browsers cannot decode SVG blobs with createImageBitmap.
                }
            }

            if (!drawable) {
                objectUrl = URL.createObjectURL(blob);
                const decodedImage = new Image();
                await new Promise((resolve, reject) => {
                    decodedImage.onload = resolve;
                    decodedImage.onerror = () => reject(new Error("Image could not be decoded for export."));
                    decodedImage.src = objectUrl;
                });
                drawable = decodedImage;
            }

            const canvas = document.createElement("canvas");
            canvas.width = drawable.width || drawable.naturalWidth;
            canvas.height = drawable.height || drawable.naturalHeight;
            if (!canvas.width || !canvas.height) throw new Error("Image has no exportable dimensions.");
            const context = canvas.getContext("2d");
            if (!context) throw new Error("Canvas export is unavailable in this browser.");
            context.drawImage(drawable, 0, 0);
            const safeSource = canvas.toDataURL("image/png");
            image.crossOrigin = "anonymous";
            image.removeAttribute("srcset");
            image.removeAttribute("sizes");
            image.src = safeSource;
            await image.decode();
        } finally {
            bitmap?.close();
            if (objectUrl) URL.revokeObjectURL(objectUrl);
        }
    }

    function isTransparent(color) {
        return !color || color === "transparent" || /^rgba\([^)]*,\s*0(?:\.0+)?\)$/i.test(color);
    }

    function roundedRect(context, x, y, width, height, radius) {
        context.beginPath();
        if (radius > 0 && typeof context.roundRect === "function") context.roundRect(x, y, width, height, radius);
        else context.rect(x, y, width, height);
    }

    function drawElementBackground(context, element, pageBounds) {
        const bounds = element.getBoundingClientRect();
        if (!bounds.width || !bounds.height) return;

        const style = getComputedStyle(element);
        const x = bounds.left - pageBounds.left;
        const y = bounds.top - pageBounds.top;
        const radius = parseFloat(style.borderTopLeftRadius) || 0;
        const gradientColors = style.backgroundImage.startsWith("linear-gradient")
            ? style.backgroundImage.match(/rgba?\([^)]*\)|#[\da-f]{3,8}/gi) || []
            : [];

        context.save();
        if (gradientColors.length > 1) {
            const gradient = context.createLinearGradient(x, y, x + bounds.width, y + bounds.height);
            gradientColors.forEach((color, index) => gradient.addColorStop(index / (gradientColors.length - 1), color));
            context.fillStyle = gradient;
            roundedRect(context, x, y, bounds.width, bounds.height, radius);
            context.fill();
        } else if (!isTransparent(style.backgroundColor)) {
            context.fillStyle = style.backgroundColor;
            roundedRect(context, x, y, bounds.width, bounds.height, radius);
            context.fill();
        }

        const borderWidth = parseFloat(style.borderTopWidth) || 0;
        if (borderWidth && style.borderTopStyle !== "none") {
            context.strokeStyle = style.borderTopColor;
            context.lineWidth = borderWidth;
            roundedRect(context, x + borderWidth / 2, y + borderWidth / 2,
                Math.max(0, bounds.width - borderWidth), Math.max(0, bounds.height - borderWidth), radius);
            context.stroke();
        }
        context.restore();
    }

    function drawPageText(context, page, pageBounds) {
        const walker = document.createTreeWalker(page, NodeFilter.SHOW_TEXT);
        const range = document.createRange();
        let textNode;
        while ((textNode = walker.nextNode())) {
            const parent = textNode.parentElement;
            const sourceText = textNode.nodeValue || "";
            if (!parent || !sourceText.trim() || /^(SCRIPT|STYLE|NOSCRIPT)$/i.test(parent.tagName)) continue;

            const style = getComputedStyle(parent);
            if (style.display === "none" || style.visibility === "hidden" || Number(style.opacity) === 0) continue;

            const fontSize = parseFloat(style.fontSize) || 12;
            context.font = `${style.fontStyle} ${style.fontVariant} ${style.fontWeight} ${fontSize}px ${style.fontFamily}`;
            context.fillStyle = style.color;
            context.textBaseline = "alphabetic";
            if ("letterSpacing" in context) context.letterSpacing = style.letterSpacing;

            const words = /\S+/g;
            let match;
            while ((match = words.exec(sourceText))) {
                range.setStart(textNode, match.index);
                range.setEnd(textNode, match.index + match[0].length);
                const text = style.textTransform === "uppercase" ? match[0].toUpperCase()
                    : style.textTransform === "lowercase" ? match[0].toLowerCase()
                        : match[0];

                for (const bounds of range.getClientRects()) {
                    const x = bounds.left - pageBounds.left;
                    const baseline = bounds.top - pageBounds.top + (bounds.height - fontSize) / 2 + fontSize * 0.82;
                    context.fillText(text, x, baseline);
                    if (parent.tagName === "S" || style.textDecorationLine.includes("line-through")) {
                        const width = context.measureText(text).width;
                        context.strokeStyle = style.textDecorationColor === "currentcolor" ? style.color : style.textDecorationColor;
                        context.lineWidth = Math.max(1, fontSize / 12);
                        context.beginPath();
                        context.moveTo(x, baseline - fontSize * 0.3);
                        context.lineTo(x + width, baseline - fontSize * 0.3);
                        context.stroke();
                    }
                }
            }
        }
    }

    async function drawPageImages(context, page, pageBounds) {
        let skipped = 0;
        for (const image of page.querySelectorAll("img")) {
            const bounds = image.getBoundingClientRect();
            if (!bounds.width || !bounds.height) continue;

            const safeImage = image.cloneNode();
            try {
                await makeImageExportSafe(safeImage);
                const x = bounds.left - pageBounds.left;
                const y = bounds.top - pageBounds.top;
                const width = bounds.width;
                const height = bounds.height;
                const style = getComputedStyle(image);
                const radius = parseFloat(style.borderTopLeftRadius) || 0;
                const sourceWidth = safeImage.naturalWidth || width;
                const sourceHeight = safeImage.naturalHeight || height;

                context.save();
                try {
                    roundedRect(context, x, y, width, height, radius);
                    context.clip();
                    if (style.objectFit === "cover") {
                        const scale = Math.max(width / sourceWidth, height / sourceHeight);
                        const cropWidth = width / scale;
                        const cropHeight = height / scale;
                        context.drawImage(safeImage, (sourceWidth - cropWidth) / 2, (sourceHeight - cropHeight) / 2,
                            cropWidth, cropHeight, x, y, width, height);
                    } else {
                        const scale = Math.min(width / sourceWidth, height / sourceHeight);
                        const drawWidth = sourceWidth * scale;
                        const drawHeight = sourceHeight * scale;
                        context.drawImage(safeImage, x + (width - drawWidth) / 2, y + (height - drawHeight) / 2,
                            drawWidth, drawHeight);
                    }
                } finally {
                    context.restore();
                }
            } catch (error) {
                skipped++;
                console.warn("Omitting an image that cannot be safely rendered in the campaign export.", error);
            }
        }
        return skipped;
    }

    async function exportPage(page, index, format) {
        const bounds = page.getBoundingClientRect();
        const width = Math.ceil(bounds.width);
        const height = Math.ceil(bounds.height);
        if (!width || !height) throw new Error("The campaign page has no exportable dimensions.");
        const canvas = document.createElement("canvas");
        canvas.width = width * 3;
        canvas.height = height * 3;
        const context = canvas.getContext("2d");
        if (!context) throw new Error("Canvas export is unavailable in this browser.");
        context.scale(3, 3);
        if (format === "jpeg") {
            context.fillStyle = "#ffffff";
            context.fillRect(0, 0, width, height);
        }

        context.save();
        context.beginPath();
        context.rect(0, 0, width, height);
        context.clip();
        for (const element of [page, ...page.querySelectorAll("*")]) drawElementBackground(context, element, bounds);
        const skippedImages = await drawPageImages(context, page, bounds);
        drawPageText(context, page, bounds);
        context.restore();

        const blob = await new Promise((resolve, reject) =>
            canvas.toBlob(result => result ? resolve(result) : reject(new Error("Image encoding failed.")), `image/${format}`, 0.96));
        downloadBlob(`campaign-page-${index + 1}.${format === "jpeg" ? "jpg" : "png"}`, blob);
        return skippedImages;
    }

    window.flyerFiles = {
        download: (name, type, base64) => {
            const bytes = Uint8Array.from(atob(base64), character => character.charCodeAt(0));
            downloadBlob(name, new Blob([bytes], { type }));
        },
        print: () => window.print(),
        exportPages: async (containerId, format) => {
            const pages = Array.from(document.querySelectorAll(`#${containerId} .campaign-page`));
            if (!pages.length) throw new Error("There are no campaign pages to export.");
            await document.fonts.ready;
            let skippedImages = 0;
            const failedPages = [];
            for (let index = 0; index < pages.length; index++) {
                try {
                    skippedImages += await exportPage(pages[index], index, format);
                } catch (error) {
                    console.error(`Could not export campaign page ${index + 1}.`, error);
                    failedPages.push(index + 1);
                }
            }
            if (failedPages.length) {
                throw new Error(`Could not export campaign page(s) ${failedPages.join(", ")}. See the browser console for details.`);
            }
            return skippedImages;
        }
    };
})();
