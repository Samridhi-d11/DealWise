import { screen, within } from '@testing-library/react';
import { expect, test } from 'vitest';
import type { StoreSaving } from '@/features/savings/api/savingsApi';
import { button, failed, find, found, openPage } from './searchTestKit';

const step = { couponCode: null, sourceUrl: null, later: false };
const amazon: StoreSaving = {
  merchant: 'Amazon',
  url: 'https://www.amazon.in/dp/B0TEST0001',
  listed: 42999,
  delivery: 0,
  payable: 40999,
  later: 2049.95,
  effective: 38949.05,
  card: 'Daily',
  memberships: [{ name: 'Amazon Prime', applied: true }],
  unvaluedPoints: null,
  steps: [
    { ...step, kind: 'Coupon', title: '₹500 off', amount: 500, couponCode: 'SAVE500' },
    { ...step, kind: 'Bank offer', title: '10% off', amount: 1500 },
    { ...step, kind: 'Card reward', title: '5% back', amount: 2049.95, later: true },
  ],
};
const croma: StoreSaving = {
  ...amazon,
  merchant: 'Croma',
  url: 'https://www.croma.com/a/p/1',
  payable: 42999,
  later: 0,
  effective: 42999,
  card: null,
  memberships: [{ name: 'Croma Plus', applied: false }],
  unvaluedPoints: 120,
  steps: [],
};
const start = (savings: unknown) =>
  openPage('/search?q=aster', ({ url }) => {
    if (url === 'search') return found;
    return url === 'lists' ? [] : savings;
  });
const store = async (name: string) =>
  (await find(name)).closest('li') ?? expect.fail('Missing store card');

test('Separates what is paid today from later rewards', async () => {
  const { calls } = start([amazon, croma]);
  await find('Lowest effective price');
  const panel = within(screen.getByRole('region', { name: 'Your best way to pay' }));
  expect(panel.getAllByText('Pay today')[0]?.nextSibling).toHaveTextContent('₹40,999');
  const effective = panel.getAllByText('Effective price').map((label) => label.nextSibling);
  expect(effective[0]).toHaveTextContent('₹38,949.05');
  expect(effective[1]).toHaveTextContent('₹42,999');
  expect(panel.getByText('Amazon Prime').parentElement).toHaveTextContent(
    'With your Amazon Prime membership',
  );
  expect(panel.getByText('Your Croma Plus membership doesn’t change this price')).toBeVisible();
  expect(panel.getByText('Pay with Daily.')).toBeVisible();
  expect(panel.getByText('SAVE500')).toBeVisible();
  expect(within(await store('Lowest effective price')).getByText('Amazon')).toBeVisible();
  expect(panel.getByText(/120 points\. Their value isn’t confirmed/)).toBeVisible();
  expect(calls.map((call) => call.url)).toContain(`savings/${found.variantId}`);
});
test('A single store is not called the lowest', async () => {
  start([croma]);
  await find('Pay today');
  expect(screen.queryByText('Lowest effective price')).not.toBeInTheDocument();
});
test('A store with unknown delivery is shown but never called the lowest', async () => {
  start([croma, { ...amazon, delivery: null }]);
  const card = within(await store('Pay today, before delivery'));
  expect(card.getByText('Amazon')).toBeVisible();
  expect(card.getByText('Delivery').nextSibling).toHaveTextContent('Not confirmed');
  expect(card.getByText('Effective price, before delivery')).toBeVisible();
  expect(screen.queryByText('Lowest effective price')).not.toBeInTheDocument();
});
test('A savings failure keeps the comparison and can be retried', async () => {
  let attempt = 0;
  const { user } = openPage('/search?q=aster', ({ url }) => {
    if (url === 'search') return found;
    if (!url.startsWith('savings')) return [];
    attempt += 1;
    return attempt === 1 ? failed(500) : [];
  });
  await find(/Couldn’t work out your savings/);
  expect(screen.getByText('Lowest total')).toBeVisible();
  await user.click(button('Retry savings'));
  expect(await find(/nothing to work out yet/)).toBeVisible();
});
