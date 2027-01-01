import { expect, test, type Page } from '@playwright/test';
import { signUp } from './account';

const phone = 'aster n5 mint 12gb ram 256gb';

async function search(page: Page, text: string) {
  await page.goto('/search');
  await page.getByRole('searchbox').fill(text);
  await page.getByRole('button', { name: 'Search' }).click();
}

test('A shopper sees the membership, the effective price and store reviews', async ({ page }) => {
  await signUp(page);
  await page.goto('/cards');
  await page.getByRole('button', { name: 'Add card' }).first().click();
  await page.getByRole('radio', { name: /Amazon Pay/ }).check();
  await page.getByRole('button', { name: 'Save card' }).click();
  await expect(page.getByRole('dialog')).toBeHidden();
  await page.goto('/memberships');
  await page.getByRole('button', { name: 'Add membership' }).first().click();
  await page.getByRole('radio', { name: /Prime/ }).check();
  await page.getByRole('button', { name: 'Save membership' }).click();
  await expect(page.getByRole('dialog')).toBeHidden();

  await search(page, phone);
  await expect(page.getByText('Sample data.', { exact: true })).toBeVisible();
  const savings = page.getByRole('region', { name: 'Your best way to pay' });
  const amazon = savings.getByRole('listitem').filter({ hasText: 'Lowest effective price' });
  await expect(amazon).toContainText('With your Amazon Prime membership');
  await expect(amazon).toContainText('Pay today₹40,999');
  await expect(amazon).toContainText('Effective price₹38,949.05');

  await page.getByRole('button', { name: 'Check reviews and offers' }).click();
  const insights = page.getByRole('region', { name: 'Reviews and store offers' });
  await expect(insights.getByText('SAMPLE250').first()).toBeVisible();
  await expect(
    insights.getByText(/Some buyers liked the battery and disliked the camera\./).first(),
  ).toBeVisible();
  await expect(insights.getByText(/hasn’t checked the terms/)).toBeVisible();
  // Offers found on a page never change the savings.
  await expect(amazon).toContainText('Effective price₹38,949.05');
});

test('A shopper plans a list within a budget', async ({ page }) => {
  await signUp(page);
  await page.goto('/lists');
  await page.getByRole('button', { name: 'Add list' }).first().click();
  await page.getByLabel('List name').fill('Festival');
  await page.getByLabel(/Budget/).fill('50000');
  await page.getByRole('button', { name: 'Save list' }).click();
  await expect(page.getByRole('dialog')).toBeHidden();
  await search(page, phone);
  await page.getByRole('button', { name: 'Add to list' }).click();
  await expect(page.getByText(/Added/)).toBeVisible();
  await page.goto('/lists');
  await page.getByRole('link', { name: /Festival/ }).click();
  await expect(page.getByText(/left in your ₹50,000 budget/)).toBeVisible();
  await expect(page.getByText('Effective price').first()).toBeVisible();
});

test('A budget is not confirmed while delivery is unknown', async ({ page }) => {
  await signUp(page);
  await page.goto('/lists');
  await page.getByRole('button', { name: 'Add list' }).first().click();
  await page.getByLabel('List name').fill('Gifts');
  await page.getByLabel(/Budget/).fill('5000');
  await page.getByRole('button', { name: 'Save list' }).click();
  await expect(page.getByRole('dialog')).toBeHidden();
  await search(page, 'pebble buds 2 black');
  await page.getByRole('button', { name: 'Add to list' }).click();
  await expect(page.getByText(/Added/)).toBeVisible();
  await page.goto('/lists');
  await page.getByRole('link', { name: /Gifts/ }).click();
  await expect(page.getByText(/can’t confirm your ₹5,000 budget/)).toBeVisible();
  await expect(page.getByText(/left in your/)).toBeHidden();
});

test('Searching asks for the exact variant before comparing', async ({ page }) => {
  await signUp(page);
  await search(page, 'aster n5 mint 12gb ram');
  await page.getByRole('button', { name: /256 GB/ }).click();
  await expect(page.getByText('Lowest total')).toBeVisible();
  await search(page, 'unlisted gadget');
  await expect(page.getByText(/No matching listing/)).toBeVisible();
});
