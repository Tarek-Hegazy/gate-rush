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
  viewport: { width: 1080, height: 1920 },
  deviceScaleFactor: 1
});

for (const screen of screens) {
  const page = await context.newPage();
  const errors = [];
  page.on('pageerror', e => errors.push(String(e)));
  page.on('console', m => { if (m.type() === 'error') errors.push(m.text()); });

  await page.goto(`${base}?capture=${screen}`, { waitUntil: 'load', timeout: 180000 });

  try {
    await page.waitForFunction(() => window.__gateRushReady === true, null, { timeout: 180000 });
  } catch (e) {
    console.log(`[shoot] ${screen}: ready flag not seen, capturing anyway`);
  }

  await page.waitForTimeout(3000);
  await page.screenshot({ path: `shots/${screen}.png` });
  console.log(`[shoot] captured ${screen}${errors.length ? ' errors: ' + errors.slice(0, 3).join(' | ') : ''}`);
  await page.close();
}

await browser.close();
