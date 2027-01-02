import { chromium } from 'playwright-core';

const url = new URL(process.argv[2]);
const sites = ['amazon.in', 'flipkart.com', 'croma.com', 'reliancedigital.in',
  'vijaysales.com', 'tatacliq.com', 'samsung.com'];
const domain = url.hostname.replace(/^www\./, '');
if (url.protocol !== 'https:' || url.port || url.username || url.password ||
    !sites.includes(domain) || (domain === 'samsung.com' && !url.pathname.startsWith('/in/'))) {
  process.exit(2);
}

async function observe(browser) {
  const page = await browser.newPage({ locale: 'en-IN', acceptDownloads: false, serviceWorkers: 'block' });
  page.setDefaultTimeout(9000);
  await page.route('**/*', route => {
    const req = route.request();
    if (req.isNavigationRequest() && req.frame() === page.mainFrame()) {
      const target = new URL(req.url());
      if (target.origin !== url.origin || (domain === 'samsung.com' && !target.pathname.startsWith('/in/'))) {
        return route.abort();
      }
    }
    return route.continue();
  });
  const target = domain === 'samsung.com' ? 'https://www.samsung.com/in/smartphones/galaxy-s25/buy/' : url.href;
  const response = await page.goto(target, { waitUntil: 'commit', timeout: 22000 });
  if (!response?.ok()) return 'HTTP ' + response?.status();
  if (domain !== 'samsung.com') {
    await page.waitForTimeout(5500);
    if (domain === 'amazon.in') {
      await page.getByText(/^Samsung Galaxy S25 5G/i).first().waitFor({ state: 'attached', timeout: 14000 }).catch(() => {});
      const body = await page.locator('body').innerText();
      const title = body.search(/^Samsung Galaxy S25 5G/im);
      if (title < 0) return 'Missing product title';
      const stock = await page.locator('#availability').allInnerTexts();
      return stock.join('\n') + '\n' + body.slice(title, title + 650);
    }
    return (await page.locator('body').innerText()).slice(0, 12000);
  }

  await page.waitForTimeout(6500);
  await page.getByText(/^256 GB/i).first().click();
  await page.waitForTimeout(3000);
  await page.getByText(/^Mint$/i).first().click();
  await page.waitForFunction(() => /SM-S931BLGC(?:INS)?\s+256 GB[｜|]\s*12 GB\s*Mint/i.test(document.body.innerText));
  await page.waitForTimeout(1800);
  const text = await page.locator('body').innerText();
  const summary = text.match(/SM-S931BLGC(?:INS)?\s+256 GB[｜|]\s*12 GB\s*Mint([\s\S]{0,550}?)(Get stock alert|Buy now)/i);
  if (!summary) return 'Selection not confirmed';
  return 'Samsung Galaxy S25 12GB 256GB Mint\n' + summary[0];
}

let browser;
try {
  browser = await chromium.launch({ channel: 'chrome', timeout: 12000 });
  process.stdout.write(await observe(browser));
} catch {
  process.stdout.write('Browser navigation or variant selection failed');
} finally {
  await browser?.close();
}
