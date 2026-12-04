// Screenshots of the EasyData MVC demo for checking skins and densities.
//
//   node skin-screenshots.mjs shoot   <baseUrl> <outDir> [skin|-] [comfortable|compact]
//   node skin-screenshots.mjs compare <dirA> <dirB>
//
// "shoot" opens the demo (samples/EasyDataBasicDemo.MVC.Net10, Development environment) and
// captures the entity list, the Orders grid, the add/edit/delete dialogs and the date picker.
// The skin and density are set as attributes on <html> before any page script runs, so the
// shots do not depend on the demo's own switcher. "-" means no skin (the default look).
// "compare" reports every pair of shots that differ, with the number of differing pixels.
// Nothing is ever saved: the delete confirmation is closed with Cancel.

import puppeteer from 'puppeteer';
import fs from 'fs';
import path from 'path';

const [mode, a, b, skinArg, densityArg] = process.argv.slice(2);

const pause = ms => new Promise(r => setTimeout(r, ms));

async function shoot(baseUrl, outDir, skin, density) {
    fs.mkdirSync(outDir, { recursive: true });
    const browser = await puppeteer.launch({ headless: true, args: ['--force-device-scale-factor=1', '--font-render-hinting=none'] });
    const page = await browser.newPage();
    await page.setViewport({ width: 1280, height: 900 });
    await page.evaluateOnNewDocument((skin, density) => {
        // the demo's switcher reads these; the attributes cover pages without it
        try {
            localStorage.setItem('ed-demo-skin', skin || '');
            localStorage.setItem('ed-demo-density', density || 'comfortable');
        } catch (e) { }
        const el = document.documentElement;
        if (skin) el.setAttribute('data-ed-skin', skin); else el.removeAttribute('data-ed-skin');
        if (density === 'compact') el.setAttribute('data-ed-density', 'compact'); else el.removeAttribute('data-ed-density');
    }, skin, density);
    // no caret blinking, no transitions: identical pixels from run to run
    const calm = () => page.addStyleTag({ content: '*,*::before,*::after{transition:none!important;animation:none!important;caret-color:transparent!important}' });
    const snap = async name => { await page.mouse.move(0, 0); await pause(250); await page.screenshot({ path: path.join(outDir, name + '.png') }); };
    const open = async url => { await page.goto(baseUrl + url, { waitUntil: 'networkidle0' }); await calm(); };

    await open('/'); await snap('01-home');
    await open('/EasyData'); await page.waitForSelector('.ed-entity-item'); await snap('02-entities');
    await open('/EasyData/Order'); await page.waitForSelector('.keg-row'); await pause(300); await snap('03-orders');

    await page.click('.keg-header-btn-plus a'); await page.waitForSelector('.kdlg-modal.is-active'); await snap('04-add-dialog');
    await page.keyboard.press('Escape'); await pause(200);
    await open('/EasyData/Order'); await page.waitForSelector('.keg-row'); await pause(300);

    await page.evaluate(() => document.querySelector('.keg-cell a').click());   // first "Edit"
    await page.waitForSelector('.kdlg-modal.is-active'); await snap('05-edit-dialog');
    await page.evaluate(() => document.querySelector('.kdlg-modal .ed-calendar-icon').parentElement.click());
    await page.waitForSelector('.kdtp'); await snap('06-date-picker');
    await open('/EasyData/Order'); await page.waitForSelector('.keg-row'); await pause(300);

    await page.evaluate(() => [...document.querySelectorAll('.keg-cell a')].find(x => x.textContent.trim() === 'Delete').click());
    await page.waitForSelector('.kdlg-modal.is-active'); await snap('07-delete-confirm');
    await page.evaluate(() => [...document.querySelectorAll('.kdlg-modal.is-active .kfrm-button')].find(x => /cancel/i.test(x.textContent))?.click());

    await browser.close();
    console.log(`saved ${fs.readdirSync(outDir).length} shots to ${outDir}`);
}

async function compare(dirA, dirB) {
    const browser = await puppeteer.launch({ headless: true });
    const page = await browser.newPage();
    let differ = 0;
    for (const f of fs.readdirSync(dirA).filter(f => f.endsWith('.png'))) {
        const pb = path.join(dirB, f);
        if (!fs.existsSync(pb)) { console.log(`${f}: missing in ${dirB}`); differ++; continue; }
        const [x, y] = [path.join(dirA, f), pb].map(p => 'data:image/png;base64,' + fs.readFileSync(p).toString('base64'));
        const n = await page.evaluate(async (x, y) => {
            const load = src => new Promise(r => { const i = new Image(); i.onload = () => r(i); i.src = src; });
            const [ia, ib] = await Promise.all([load(x), load(y)]);
            if (ia.width !== ib.width || ia.height !== ib.height) return -1;
            const px = img => { const c = document.createElement('canvas'); c.width = img.width; c.height = img.height; const g = c.getContext('2d'); g.drawImage(img, 0, 0); return g.getImageData(0, 0, c.width, c.height).data; };
            const da = px(ia), db = px(ib); let d = 0;
            for (let i = 0; i < da.length; i += 4) if (da[i] !== db[i] || da[i + 1] !== db[i + 1] || da[i + 2] !== db[i + 2]) d++;
            return d;
        }, x, y);
        if (n) { differ++; console.log(`${f}: ${n < 0 ? 'size differs' : n + ' pixels differ'}`); }
        else console.log(`${f}: identical`);
    }
    await browser.close();
    process.exitCode = differ ? 1 : 0;
}

if (mode === 'shoot') await shoot(a.replace(/\/$/, ''), b, skinArg && skinArg !== '-' ? skinArg : '', densityArg || 'comfortable');
else if (mode === 'compare') await compare(a, b);
else { console.log('usage: shoot <baseUrl> <outDir> [skin|-] [comfortable|compact] | compare <dirA> <dirB>'); process.exitCode = 2; }
