import { screen, within } from '@testing-library/react';
import { expect, test } from 'vitest';
import { button, failed, find, found, openPage } from '@/features/search/pages/searchTestKit';
import type { Plan } from '../api/planApi';

const list = { id: '11111111-1111-4111-8111-111111111111', name: 'Festival', budget: 50000 };
const phone = {
  variantId: found.variantId!,
  product: 'Aster N5',
  variant: '256 GB · Mint',
  quantity: 1,
};
const step = { couponCode: null, sourceUrl: null, later: false };
const order = {
  merchant: 'Amazon',
  goods: 42999,
  delivery: 0,
  payable: 42499,
  effective: 40499,
  deliveryConfirmed: true,
  memberships: [{ name: 'Amazon Prime', applied: true }],
  card: 'Daily',
  unvaluedPoints: 1200,
  items: [{ ...phone, unitPrice: 42999, url: 'https://www.amazon.in/dp/B0TEST0001' }],
  steps: [
    { ...step, kind: 'Coupon', title: '₹500 off', amount: 500, couponCode: 'SAVE500' },
    { ...step, kind: 'Card reward', title: '5% back', amount: 2000, later: true },
  ],
};
const best = {
  merchants: ['Amazon', 'Croma'],
  payable: 43499,
  later: 2000,
  effective: 41499,
  withinBudget: true,
  deliveryConfirmed: true,
};
const plan: Plan = {
  best,
  oneStore: { ...best, merchants: ['Amazon'], effective: 41999 },
  isExact: true,
  sharedLimit: false,
  orders: [
    order,
    {
      ...order,
      merchant: 'Croma',
      goods: 1000,
      payable: 1000,
      effective: 1000,
      memberships: [],
      steps: [],
      card: null,
    },
  ],
  unpriced: [],
};
const open = (result: unknown = plan) =>
  openPage(`/lists?list=${list.id}`, ({ url, method }) => {
    if (method) return undefined;
    return url.endsWith('/plan') ? result : { ...list, items: [phone] };
  });

test('Creates a list and keeps the form open when saving fails', async () => {
  let attempts = 0;
  const { user, calls } = openPage('/lists', ({ method }) => {
    if (!method) return [];
    attempts += 1;
    return attempts === 1 ? failed(500) : { id: list.id };
  });
  await find('No lists yet');
  await user.click(button('Add list'));
  await user.click(button('Save list'));
  expect(await find('Enter a name for this list.')).toBeVisible();
  await user.type(screen.getByLabelText('List name'), ' Festival ');
  await user.type(screen.getByLabelText(/Budget/), '50000');
  await user.click(button('Save list'));
  expect(await find(/Couldn’t save this change/)).toBeVisible();
  await user.click(button('Save list'));
  expect(await find('List created.')).toBeVisible();
  expect(calls.filter((call) => call.method === 'POST').at(-1)?.data).toEqual({
    name: 'Festival',
    budget: 50000,
  });
});
test('Shows a split plan with today’s payment apart from later rewards', async () => {
  open();
  expect(await find('₹43,499')).toBeVisible();
  expect(screen.getByText('₹41,499 effective price after ₹2,000 in later rewards')).toBeVisible();
  expect(screen.getByText(/Splitting the order saves ₹500.*Amazon/)).toBeVisible();
  expect(screen.getByText('₹6,501 left in your ₹50,000 budget.')).toBeVisible();
  const amazon = within(screen.getByRole('heading', { name: 'Amazon' }).closest('li')!);
  expect(amazon.getByText('Pay today').nextSibling).toHaveTextContent('₹42,499');
  expect(amazon.getByText('SAVE500')).toBeVisible();
  expect(amazon.getByText(/earn 1,200 points\. Their value isn’t confirmed/)).toBeVisible();
  expect(amazon.getByText('Amazon Prime')).toBeVisible();
  expect(amazon.getByText('Effective price').nextSibling).toHaveTextContent('₹40,499');
  expect(screen.queryByText(/a cheaper one may exist/)).not.toBeInTheDocument();
  expect(screen.getByText(/assume your full reward limit is still available/)).toBeVisible();
});
test('Never calls a split that costs more a saving', async () => {
  open({
    ...plan,
    oneStore: {
      ...best,
      merchants: ['Amazon'],
      payable: 52000,
      effective: 41244,
      withinBudget: false,
    },
  });
  expect(
    await find(
      /lowers today’s payment by ₹8,501 .* Amazon, but costs ₹255 more after later rewards/,
    ),
  ).toBeVisible();
  expect(screen.queryByText(/Splitting the order saves/)).not.toBeInTheDocument();
});
test('States missing prices, a blown budget and an approximate plan', async () => {
  open({
    ...plan,
    best: { ...best, payable: 60000, withinBudget: false },
    oneStore: null,
    isExact: false,
    unpriced: [phone],
  });
  expect(await find(/₹10,000 over your ₹50,000 budget/)).toBeVisible();
  expect(screen.getByText(/a cheaper one may exist/)).toBeVisible();
  expect(screen.getByText(/No single store has a complete price/)).toBeVisible();
  expect(screen.getByRole('link', { name: 'Check price of Aster N5' })).toHaveAttribute(
    'href',
    '/search?q=Aster%20N5%20256%20GB%20Mint&saved=1',
  );
});
test('Says when delivery is not confirmed and links to the gift card', async () => {
  const voucher = {
    ...step,
    kind: 'Gift voucher',
    title: 'Buy ₹5,000 of vouchers from Fixture',
    amount: 100,
    sourceUrl: 'https://example.invalid/gift',
  };
  open({
    ...plan,
    best: { ...best, withinBudget: null, deliveryConfirmed: false },
    orders: [{ ...order, deliveryConfirmed: false, steps: [voucher] }],
  });
  expect(await find(/to pay today, before delivery that isn’t confirmed/)).toBeVisible();
  expect(
    screen.getByText(
      'We can’t confirm your ₹50,000 budget until delivery is known. ₹6,501 is left for delivery.',
    ),
  ).toBeVisible();
  expect(screen.queryByText(/left in your/)).not.toBeInTheDocument();
  expect(screen.getByText('Pay today, before delivery')).toBeVisible();
  expect(screen.getByText('Delivery').nextSibling).toHaveTextContent('Not confirmed');
  expect(screen.queryByText(/Splitting the order saves/)).not.toBeInTheDocument();
  expect(screen.getByRole('link', { name: 'Buy the gift card first' })).toHaveAttribute(
    'href',
    voucher.sourceUrl,
  );
});
test('Changes quantity and deletes only after confirmation', async () => {
  const { user, calls } = open();
  await find('₹43,499');
  await user.selectOptions(screen.getByLabelText('Quantity of Aster N5'), '3');
  expect(calls.find((call) => call.method === 'PUT')).toMatchObject({
    url: `lists/${list.id}/items/${phone.variantId}`,
    data: { quantity: 3 },
  });
  await user.click(button('Delete list'));
  expect(calls.some((call) => call.method === 'DELETE')).toBe(false);
  await user.click(within(screen.getByRole('dialog')).getByRole('button', { name: 'Delete list' }));
  expect(calls.find((call) => call.method === 'DELETE')?.url).toBe(`lists/${list.id}`);
});
test('Adds the compared variant to the chosen list', async () => {
  const other = { ...list, id: '22222222-2222-4222-8222-222222222222', name: 'Home', items: 0 };
  let attempts = 0;
  const { user, calls } = openPage('/search?q=aster', ({ url, method }) => {
    if (method) return (attempts += 1) === 1 ? failed(409, 'list_duplicate') : undefined;
    if (url === 'search') return found;
    return url === 'lists' ? [{ ...list, items: 1 }, other] : [];
  });
  await user.selectOptions(await screen.findByLabelText('Shopping list'), 'Home');
  await user.click(button('Add to list'));
  expect(await find(/Already on this list/)).toBeVisible();
  await user.click(button('Add to list'));
  expect(await screen.findByRole('link', { name: 'Home' })).toBeVisible();
  expect(calls.filter((call) => call.method).at(-1)?.data).toEqual({
    variantId: found.variantId,
    quantity: 1,
  });
});
test('A second list cannot take the same name in other letters', async () => {
  const { user, calls } = openPage('/lists', ({ method }) =>
    method ? { id: list.id } : [{ ...list, items: 0 }],
  );
  await find(list.name);
  await user.click(button('Add list'));
  await user.type(screen.getByLabelText('List name'), ` ${list.name.toUpperCase()} `);
  await user.click(button('Save list'));
  expect(await find('You already have a list with this name.')).toBeVisible();
  expect(calls.filter((call) => call.method)).toHaveLength(0);
});
test('Rejects a name without letters and a budget that is not an amount', async () => {
  const { user, calls } = openPage('/lists', () => []);
  await find('No lists yet');
  await user.click(button('Add list'));
  await user.type(screen.getByLabelText('List name'), '!!!');
  await user.type(screen.getByLabelText(/Budget/), '12abc');
  await user.click(button('Save list'));
  expect(await find('Include letters or numbers in the name.')).toBeVisible();
  expect(await find(/at most 2 decimals/)).toBeVisible();
  expect(calls.filter((call) => call.method)).toHaveLength(0);
});
