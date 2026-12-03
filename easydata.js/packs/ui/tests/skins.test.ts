import "./dom-setup";

import { expect } from "@olton/latte";
import { EasyDataTable, DataType } from "@easydata/core";
import * as fs from "fs";
import * as path from "path";

import { EasyGrid } from "../src/grid/easy_grid";
import { AutoResizeColumns } from "../src/grid/easy_grid_options";
import { applySkin, getSkin, getSkinUrl, builtInSkins, SKIN_CHANGED_EVENT } from "../src/skins/skins";

const root = () => document.documentElement;
const skinLinks = () => Array.from(document.querySelectorAll<HTMLLinkElement>("link[data-ed-skin-css]"));

/** jsdom does not load stylesheets: fire "load" on every link added while fn runs. */
async function withLoadedLinks(fn: () => Promise<void>) {
    const observer = new MutationObserver(records => records.forEach(r => r.addedNodes.forEach(n => {
        if ((n as Element).tagName === "LINK") setTimeout(() => n.dispatchEvent(new (window as any).Event("load")), 0);
    })));
    observer.observe(document.head, { childList: true });
    try { await fn(); } finally { observer.disconnect(); }
}

function reset() {
    root().removeAttribute("data-ed-skin");
    root().removeAttribute("data-ed-density");
    skinLinks().forEach(l => l.remove());
}

describe("skins: applySkin / getSkin", () => {
    beforeEach(reset);
    afterEach(reset);

    it("reports the default look when no attribute is set", () => {
        expect(getSkin()).toBeDeepEqual({ skin: null, density: "comfortable" });
    });

    it("sets and removes the skin and density attributes on <html>", async () => {
        await applySkin({ skin: "mint", density: "compact" });
        expect(root().getAttribute("data-ed-skin")).toBe("mint");
        expect(root().getAttribute("data-ed-density")).toBe("compact");
        expect(getSkin()).toBeDeepEqual({ skin: "mint", density: "compact" });

        await applySkin({ skin: null, density: "comfortable" });
        expect(root().hasAttribute("data-ed-skin")).toBe(false);
        expect(root().hasAttribute("data-ed-density")).toBe(false);
    });

    it("keeps what is not mentioned", async () => {
        await applySkin({ skin: "sage", density: "compact" });
        await applySkin({ density: "comfortable" });
        expect(getSkin()).toBeDeepEqual({ skin: "sage", density: "comfortable" });
        await applySkin({ skin: "espresso" });
        expect(getSkin()).toBeDeepEqual({ skin: "espresso", density: "comfortable" });
    });

    it("loads the skin's stylesheet from baseUrl and swaps it on the next change", async () => {
        await withLoadedLinks(async () => {
            await applySkin({ skin: "clarity", baseUrl: "/lib/easydata/skins" });
            expect(skinLinks().map(l => l.getAttribute("href"))).toBeDeepEqual(["/lib/easydata/skins/easydata.skin.clarity.min.css"]);

            await applySkin({ skin: "espresso", baseUrl: "/lib/easydata/skins/", minified: false,
                extraStylesheets: s => [`/css/skins/${s}.css`] });
            expect(skinLinks().map(l => l.getAttribute("href"))).toBeDeepEqual(
                ["/lib/easydata/skins/easydata.skin.espresso.css", "/css/skins/espresso.css"]);

            await applySkin({ skin: null, baseUrl: "/lib/easydata/skins/" });
            expect(skinLinks().length).toBe(0);
        });
    });

    it("sets the attribute only after the new stylesheet has loaded", async () => {
        let attrWhenAdded: string | null = "unset";
        const observer = new MutationObserver(() => { attrWhenAdded = root().getAttribute("data-ed-skin"); });
        observer.observe(document.head, { childList: true });
        await withLoadedLinks(() => applySkin({ skin: "mint", baseUrl: "/s/" }));
        observer.disconnect();
        expect(attrWhenAdded).toBe(null);
        expect(root().getAttribute("data-ed-skin")).toBe("mint");
    });

    it("fires ed-skin-changed only when something changed", async () => {
        const seen: any[] = [];
        const onChange = (e: Event) => seen.push((e as CustomEvent).detail);
        document.addEventListener(SKIN_CHANGED_EVENT, onChange);
        await applySkin({ skin: "mint" });
        await applySkin({ skin: "mint" });
        await applySkin({ density: "compact" });
        document.removeEventListener(SKIN_CHANGED_EVENT, onChange);
        expect(seen).toBeDeepEqual([{ skin: "mint", density: "comfortable" }, { skin: "mint", density: "compact" }]);
    });

    it("keeps a skin that is still loading when the density changes meanwhile", async () => {
        const added: HTMLLinkElement[] = [];
        const observer = new MutationObserver(rs => rs.forEach(r => r.addedNodes.forEach(n => {
            if ((n as Element).tagName === "LINK") added.push(n as HTMLLinkElement);
        })));
        observer.observe(document.head, { childList: true });

        const first = applySkin({ skin: "hacker-press-night", baseUrl: "/s/" });
        const second = applySkin({ density: "compact", baseUrl: "/s/" });
        await new Promise(r => setTimeout(r, 0));
        expect(root().hasAttribute("data-ed-skin")).toBe(false);   // nothing changes before the CSS is in
        added.forEach(l => l.dispatchEvent(new (window as any).Event("load")));
        await Promise.all([first, second]);
        observer.disconnect();

        expect(getSkin()).toBeDeepEqual({ skin: "hacker-press-night", density: "compact" });
        expect(skinLinks().map(l => l.getAttribute("href"))).toBeDeepEqual(["/s/easydata.skin.hacker-press-night.min.css"]);
    });

    it("lets the newest skin win when an older one finishes loading last", async () => {
        const added: HTMLLinkElement[] = [];
        const observer = new MutationObserver(rs => rs.forEach(r => r.addedNodes.forEach(n => {
            if ((n as Element).tagName === "LINK") added.push(n as HTMLLinkElement);
        })));
        observer.observe(document.head, { childList: true });

        const first = applySkin({ skin: "mint", baseUrl: "/s/" });
        const second = applySkin({ skin: "espresso", baseUrl: "/s/" });
        await new Promise(r => setTimeout(r, 0));
        added[1].dispatchEvent(new (window as any).Event("load"));   // espresso first
        await second;
        expect(getSkin().skin).toBe("espresso");
        added[0].dispatchEvent(new (window as any).Event("load"));   // then mint, too late
        await first;
        observer.disconnect();

        expect(getSkin().skin).toBe("espresso");
        expect(skinLinks().map(l => l.getAttribute("href"))).toBeDeepEqual(["/s/easydata.skin.espresso.min.css"]);
    });

    it("builds skin URLs with or without a trailing slash", () => {
        expect(getSkinUrl("https://cdn.korzh.com/ed/1.7.0/skins", "sage")).toBe("https://cdn.korzh.com/ed/1.7.0/skins/easydata.skin.sage.min.css");
        expect(getSkinUrl("/x/", "sage", false)).toBe("/x/easydata.skin.sage.css");
    });

    it("lists the same skins as assets/css/skins/skins.json, and each has its CSS file", () => {
        const dir = path.join(__dirname, "..", "assets", "css", "skins");
        const json = JSON.parse(fs.readFileSync(path.join(dir, "skins.json"), "utf8"));
        expect(builtInSkins).toBeDeepEqual(json);
        for (const s of builtInSkins) {
            const css = fs.readFileSync(path.join(dir, s.id + ".css"), "utf8");
            expect(css.includes(`:root[data-ed-skin="${s.id}"]`)).toBe(true);
        }
    });
});

describe("skins: EasyGrid.relayout", () => {
    beforeEach(reset);
    afterEach(reset);

    function makeGrid() {
        const table = new EasyDataTable({ inMemory: true });
        table.columns.add({ id: "name", label: "Name", type: DataType.String });
        table.addRow(["Alice"]);
        const slot = document.createElement("div");
        document.body.appendChild(slot);
        const grid = new EasyGrid({ slot, dataTable: table, useRowNumeration: false, paging: { enabled: false },
            columnWidths: { autoResize: AutoResizeColumns.Once } });
        return { grid, table, slot };
    }

    it("forgets the auto-fitted widths but keeps the ones the user set", () => {
        const { grid, table } = makeGrid();
        grid["calculatedColumnWidths"].set("name", 123);
        table.columns.get(0).calculatedWidth = 123;
        grid["manualColumnWidths"].set("name", 200);

        grid.relayout();

        expect(grid["calculatedColumnWidths"].size).toBe(0);
        expect(grid["manualColumnWidths"].get("name")).toBe(200);
    });

    it("runs on ed-skin-changed, and stops listening once the grid has left the page", async () => {
        const { grid, slot } = makeGrid();
        let calls = 0;
        const original = grid.relayout.bind(grid);
        grid.relayout = () => { calls++; original(); };

        await applySkin({ skin: "mint" });
        expect(calls).toBe(1);

        slot.remove();
        await applySkin({ skin: "sage" });
        await applySkin({ skin: "clarity" });
        expect(calls).toBe(1);
    });
});
