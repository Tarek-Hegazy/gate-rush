// Opens the real WebGL build in headless Chromium and captures one screenshot per screen.
import { chromium } from 'playwright';
import { mkdirSync } from 'node:fs';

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

for (const screen of screens) {
  const page = await context.newPage();
  page.setDefaultTimeout(120000);
  const errors = [];
  page.on('pageerror', e => errors.push(String(e)));
  page.on('console', m => { if (m.type() === 'error') errors.push(m.text()); });

  try {
    await page.goto(`${base}?capture=${screen}`, { waitUntil: 'domcontentloaded', timeout: 120000 });

    await page
      .waitForFunction(() => !!document.querySelector('#unity-canvas'), null, { timeout: 60000 })
      .catch(() => console.log(`[shoot] ${screen}: canvas not found`));

    await page.waitForTimeout(25000);

    await page.screenshot({ path: `shots/${screen}.png`, timeout: 120000, animations: 'disabled' });
    console.log(`[shoot] captured ${screen}${errors.length ? ' errors: ' + errors.slice(0, 3).join(' | ') : ''}`);
  } catch (e) {
    console.log(`[shoot] FAILED ${screen}: ${String(e).slice(0, 400)}`);
  } finally {
    await page.close().catch(() => {});
  }
}

await browser.close();
