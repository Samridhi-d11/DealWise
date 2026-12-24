import { expect, test } from '@playwright/test';
import { signUp } from './account';

test('Private pages need a login, and a session survives a reload', async ({ page }) => {
  await page.goto('/lists');
  await expect(page).toHaveURL(/\/login/);
  const { email, password } = await signUp(page);
  await page.reload();
  await expect(page).toHaveURL(/\/home$/);
  await page.getByRole('button', { name: 'Log out' }).click();
  await expect(page).toHaveURL(/\/login/);
  await page.getByLabel('Email address').fill(email);
  await page.getByLabel('Password', { exact: true }).fill('wrong-Password1!');
  await page.getByRole('button', { name: 'Log in' }).click();
  await expect(page.getByRole('alert')).toBeVisible();
  await page.getByLabel('Password', { exact: true }).fill(password);
  await page.getByRole('button', { name: 'Log in' }).click();
  await expect(page).toHaveURL(/\/home$/);
});
