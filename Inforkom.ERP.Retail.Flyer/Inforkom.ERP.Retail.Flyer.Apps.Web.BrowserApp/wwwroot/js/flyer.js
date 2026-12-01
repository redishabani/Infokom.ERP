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

    function inlineStyles(source, target) {
        const computed = getComputedStyle(source);
        for (const property of computed) target.style.setProperty(property, computed.getPropertyValue(property), computed.getPropertyPriority(property));
        for (let index = 0; index < source.children.length; index++) {
            inlineStyles(source.children[index], target.children[index]);
        }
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

    function replaceWithImagePlaceholder(image) {
        const placeholder = document.createElement("div");
        placeholder.className = "image-placeholder";
        placeholder.textContent = image.alt || "Image unavailable";
        const computed = getComputedStyle(image);
        placeholder.style.width = computed.width;
        placeholder.style.height = computed.height;
        placeholder.style.minWidth = computed.width;
        placeholder.style.display = "grid";
        placeholder.style.placeItems = "center";
        placeholder.style.overflow = "hidden";
        placeholder.style.textAlign = "center";
        image.replaceWith(placeholder);
    }

    async function sanitizeExportImages(clone) {
        const images = Array.from(clone.querySelectorAll("img"));
        let skipped = 0;
        await Promise.all(images.map(async image => {
            try {
                await makeImageExportSafe(image);
            } catch (error) {
                skipped++;
                console.warn("Omitting an image that cannot be safely rendered in the campaign export.", error);
                replaceWithImagePlaceholder(image);
            }
        }));

        for (const element of [clone, ...clone.querySelectorAll("*")]) {
            for (const property of Array.from(element.style)) {
                if (/url\s*\(/i.test(element.style.getPropertyValue(property))) {
                    element.style.setProperty(property, "none", "important");
                    skipped++;
                }
            }
        }
        return skipped;
    }

    async function exportPage(page, index, format) {
        const clone = page.cloneNode(true);
        inlineStyles(page, clone);
        clone.style.margin = "0";
        clone.style.transform = "none";
        const skippedImages = await sanitizeExportImages(clone);
        const bounds = page.getBoundingClientRect();
        const width = Math.ceil(bounds.width);
        const height = Math.ceil(bounds.height);
        if (!width || !height) throw new Error("The campaign page has no exportable dimensions.");
        const markup = new XMLSerializer().serializeToString(clone);
        const xhtml = `<div xmlns="http://www.w3.org/1999/xhtml" style="width:${width}px;height:${height}px;overflow:hidden">${markup}</div>`;
        const svg = `<svg xmlns="http://www.w3.org/2000/svg" width="${width * 3}" height="${height * 3}" viewBox="0 0 ${width} ${height}"><foreignObject width="${width}" height="${height}">${xhtml}</foreignObject></svg>`;
        const image = new Image();
        const svgUrl = URL.createObjectURL(new Blob([svg], { type: "image/svg+xml;charset=utf-8" }));
        try {
            await new Promise((resolve, reject) => {
                image.onload = resolve;
                image.onerror = () => reject(new Error("Could not render this A4 page for image export."));
                image.src = svgUrl;
            });
            const canvas = document.createElement("canvas");
            canvas.width = width * 3;
            canvas.height = height * 3;
            const context = canvas.getContext("2d");
            if (!context) throw new Error("Canvas export is unavailable in this browser.");
            if (format === "jpeg") {
                context.fillStyle = "#ffffff";
                context.fillRect(0, 0, canvas.width, canvas.height);
            }
            context.drawImage(image, 0, 0, canvas.width, canvas.height);
            const blob = await new Promise((resolve, reject) =>
                canvas.toBlob(result => result ? resolve(result) : reject(new Error("Image encoding failed.")), `image/${format}`, 0.96));
            downloadBlob(`campaign-page-${index + 1}.${format === "jpeg" ? "jpg" : "png"}`, blob);
            return skippedImages;
        } catch (error) {
            if (error?.name === "SecurityError") {
                throw new Error("The campaign page still contains an image or resource that cannot be exported because of browser cross-origin restrictions.", { cause: error });
            }
            throw error;
        } finally {
            URL.revokeObjectURL(svgUrl);
        }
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
