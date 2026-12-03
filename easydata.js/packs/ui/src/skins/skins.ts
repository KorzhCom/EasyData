/** Skins and density of the EasyData widgets.
 *
 * A skin is a stylesheet (easydata.skin.<id>.css) that sets the --ed-* CSS variables; it takes
 * effect when <html> carries data-ed-skin="<id>". The density is a second attribute,
 * data-ed-density="compact", handled by easydata.css itself. These functions set the two
 * attributes, load the skin's stylesheet and tell the grids on the page to measure themselves
 * again. They save nothing: keeping the user's choice is up to the page. */

/** Fired on document after a skin or density change has taken effect. */
export const SKIN_CHANGED_EVENT = 'ed-skin-changed';

export type SkinDensity = 'comfortable' | 'compact';

export interface SkinInfo {
    id: string;
    name: string;
    mode: 'light' | 'dark';
}

/** The skins shipped with EasyData, light ones first (the same list as assets/css/skins/skins.json). */
export const builtInSkins: ReadonlyArray<SkinInfo> = [
    { id: 'clarity', name: 'Clarity', mode: 'light' },
    { id: 'sage', name: 'Editorial Sage', mode: 'light' },
    { id: 'mint', name: 'Soft Mint', mode: 'light' },
    { id: 'slate-teal', name: 'Slate Teal', mode: 'light' },
    { id: 'hacker-press', name: 'Hacker Press', mode: 'light' },
    { id: 'slate-teal-night', name: 'Slate Teal Night', mode: 'dark' },
    { id: 'espresso', name: 'Espresso', mode: 'dark' },
    { id: 'hacker-press-night', name: 'Hacker Press Night', mode: 'dark' },
];

export interface ApplySkinOptions {
    /** The skin's id; null or '' for the default look. Leave it out to keep the current skin. */
    skin?: string | null;
    /** Leave it out to keep the current density. */
    density?: SkinDensity;
    /** Where the skin files are, e.g. 'https://cdn.korzh.com/ed/1.7.0/skins/'. When given, the
     * skin's stylesheet is added to the page and the previous skin's one removed; without it,
     * the page is expected to load the skin's CSS itself. */
    baseUrl?: string;
    /** Load easydata.skin.<id>.min.css (true, the default) or the readable easydata.skin.<id>.css. */
    minified?: boolean;
    /** Further stylesheets that belong to the skin, such as the page's own styles for it. They
     * are swapped together with the skin's stylesheet. */
    extraStylesheets?: (skin: string) => string[];
}

const SKIN_ATTR = 'data-ed-skin';
const DENSITY_ATTR = 'data-ed-density';
const LINK_ATTR = 'data-ed-skin-css';

/** The skin and density in effect now. */
export function getSkin(): { skin: string | null, density: SkinDensity } {
    const root = document.documentElement;
    return {
        skin: root.getAttribute(SKIN_ATTR) || null,
        density: root.getAttribute(DENSITY_ATTR) === 'compact' ? 'compact' : 'comfortable',
    };
}

/** The URL of a skin's stylesheet under baseUrl. */
export function getSkinUrl(baseUrl: string, skin: string, minified = true): string {
    return baseUrl.replace(/\/?$/, '/') + `easydata.skin.${skin}${minified ? '.min' : ''}.css`;
}

/** The skin and density asked for by the newest applySkin call that has not taken effect yet. */
let requested: { skin: string | null, density: SkinDensity } | null = null;
/** Counts applySkin calls; only the newest one changes the page. */
let callSeq = 0;
/** Settles when the newest applySkin call has taken effect. */
let latestCall: Promise<void> = Promise.resolve();
/** A managed link's load, and a way to settle it early when the link is removed before loading. */
const linkLoads = new WeakMap<HTMLLinkElement, { promise: Promise<void>, settle: () => void }>();

/** Switches the skin and/or the density. The new stylesheets are loaded before the attributes
 * change, so the page never shows a half-styled state. Resolves once the change is in effect
 * and the 'ed-skin-changed' event has been fired (grids re-measure themselves on it).
 *
 * Calls may overlap (a density change while a skin is still loading): each one starts from
 * what the previous call asked for, only the newest one changes the page, and every pending
 * call resolves once that newest one has taken effect. */
export function applySkin(options: ApplySkinOptions): Promise<void> {
    const base = requested || getSkin();
    const skin = options.skin === undefined ? base.skin : (options.skin || null);
    const density = options.density || base.density;
    requested = { skin, density };
    const call = ++callSeq;

    const manageLinks = options.baseUrl !== undefined || !!options.extraStylesheets;
    const hrefs: string[] = [];
    if (manageLinks && skin) {
        if (options.baseUrl !== undefined) hrefs.push(getSkinUrl(options.baseUrl, skin, options.minified !== false));
        if (options.extraStylesheets) hrefs.push(...options.extraStylesheets(skin));
    }

    const currentLinks = Array.from(document.querySelectorAll<HTMLLinkElement>(`link[${LINK_ATTR}]`));
    const loads: Promise<void>[] = [];
    const newLinks: HTMLLinkElement[] = [];
    if (manageLinks) {
        for (const href of hrefs) {
            const existing = currentLinks.find(l => l.getAttribute('href') === href);
            if (existing) {
                // possibly added by an earlier call and still loading
                const pending = linkLoads.get(existing);
                if (pending) loads.push(pending.promise);
                newLinks.push(existing);
                continue;
            }
            const link = document.createElement('link');
            link.rel = 'stylesheet';
            link.href = href;
            link.setAttribute(LINK_ATTR, skin);
            let settle: () => void = () => {};
            const promise = new Promise<void>(resolve => { settle = resolve; });
            link.addEventListener('load', () => settle());
            link.addEventListener('error', () => settle());   // show what we can rather than hang
            linkLoads.set(link, { promise, settle });
            loads.push(promise);
            document.head.appendChild(link);
            newLinks.push(link);
        }
    }

    const done: Promise<void> = Promise.all(loads).then(() => {
        if (call !== callSeq) return latestCall;   // a newer call took over: settle with it
        requested = null;

        const root = document.documentElement;
        const before = getSkin();
        if (skin) root.setAttribute(SKIN_ATTR, skin); else root.removeAttribute(SKIN_ATTR);
        if (density === 'compact') root.setAttribute(DENSITY_ATTR, 'compact'); else root.removeAttribute(DENSITY_ATTR);
        if (manageLinks) {
            // every managed link but this call's, including ones earlier calls added and never used
            Array.from(document.querySelectorAll<HTMLLinkElement>(`link[${LINK_ATTR}]`))
                .filter(l => newLinks.indexOf(l) < 0)
                .forEach(l => {
                    const pending = linkLoads.get(l);
                    if (pending) pending.settle();
                    l.parentNode && l.parentNode.removeChild(l);
                });
        }
        if (skin !== before.skin || density !== before.density) {
            const view: any = document.defaultView || window;
            document.dispatchEvent(new view.CustomEvent(SKIN_CHANGED_EVENT, { detail: { skin, density } }));
        }
    });
    latestCall = done;
    return done;
}
