import { randomUUID } from 'node:crypto';
import { expect, type Page } from '@playwright/test';

export type Account = { email: string; password: string };

export async function signUp(page: Page): Promise<Account> {
  const account = { email: `e2e-${randomUUID()}@example.invalid`, password: `${randomUUID()}Aa1!` };
  const field = (label: string) => page.getByLabel(label, { exact: true });
  await page.goto('/signup');
  await field('Full name').fill('Sample Shopper');
  await field('Email address').fill(account.email);
  await field('Mobile number').fill('9000000000');
  await field('Password').fill(account.password);
  await field('Confirm password').fill(account.password);
  await page.getByRole('button', { name: 'Continue' }).click();
  await field('Address line 1').fill('1 Test Road');
  await field('City').fill('Bengaluru');
  await field('State').selectOption('Karnataka');
  await field('PIN code').fill('560001');
  await page.getByRole('button', { name: 'Create account' }).click();
  await expect(page).toHaveURL(/\/home$/);
  return account;
}
