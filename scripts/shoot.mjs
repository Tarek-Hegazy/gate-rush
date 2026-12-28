// Opens the real WebGL build in headless Chromium and captures one screenshot per screen.
import { chromium } from 'playwright';
import { mkdirSync, writeFileSync } from 'node:fs';

const screens = ['splash', 'home', 'game', 'win', 'loss', 'upgrade', 'cards'];
const base = 'http://127.0.0.1:8080/index.html';

mkdirSync('shots', { recursive: true });

const browser = await chromium.launch({
  args: [
    '--use-gl=angle',
    '--use-angle=swiftshader',
    '--enable-unsafe-swiftshader',
    '--disable-dev-shm-usage',
    '--no-sandbox',
    '--ignore-gpu-blocklist'
  ]
});

const context = await browser.newContext({
  viewport: { width: 810, height: 1440 },
  deviceScaleFactor: 1
});

const report = [];

for (const screen of screens) {
  const page = await context.newPage();
  page.setDefaultTimeout(120000);
  const errors = [];
  page.on('pageerror', e => errors.push('pageerror: ' + String(e)));
  page.on('console', m => {
    const t = m.text();
    if (m.type() === 'error' || t.includes('[GateRush]') || t.includes('[shoot]')) errors.push(m.type() + ': ' + t);
  });

  let ready = false;
  let shown = 'none';
  try {
    await page.goto(`${base}?capture=${screen}`, { waitUntil: 'domcontentloaded', timeout: 120000 });

    await page
      .waitForFunction(() => !!document.querySelector('#unity-canvas'), null, { timeout: 60000 })
      .catch(() => console.log(`[shoot] ${screen}: canvas not found`));

    ready = await page
      .waitForFunction(s => window.__gateRushScreen === s, screen, { timeout: 150000 })
      .then(() => true)
      .catch(() => false);

    shown = await page.evaluate(() => window.__gateRushScreen || 'none');

    await page.waitForTimeout(ready ? 2500 : 20000);

    await page.screenshot({ path: `shots/${screen}.png`, timeout: 120000, animations: 'disabled' });
    console.log(`[shoot] captured ${screen} ready=${ready} shown=${shown}`);
  } catch (e) {
    console.log(`[shoot] FAILED ${screen}: ${String(e).slice(0, 400)}`);
  } finally {
    const uniq = [...new Set(errors)];
    if (uniq.length) console.log(`[shoot] ${screen} console:\n` + uniq.slice(0, 12).join('\n'));
    report.push({ screen, ready, shown, errors: uniq.slice(0, 20) });
    await page.close().catch(() => {});
  }
}

writeFileSync('shots/_report.json', JSON.stringify(report, null, 2));
console.log('[shoot] report:\n' + JSON.stringify(report.map(r => ({ s: r.screen, ready: r.ready, shown: r.shown, errs: r.errors.length }))));

await browser.close();
