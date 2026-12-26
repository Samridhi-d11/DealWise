import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { Provider } from 'react-redux';
import { MemoryRouter } from 'react-router-dom';
import { expect, test, vi } from 'vitest';
import { createAppStore } from '@/app/store/store';
import SessionRoutes from '@/features/authentication/SessionRoutes';
import * as session from '@/features/authentication/api/session';
import type { CardEstimate, Rate } from '../api/benefitsApi';

const stores = [
  { code: 'AMAZON', name: 'Amazon' },
  { code: 'FLIPKART', name: 'Flipkart' },
];
const standard: Rate = {
  rate: '3% back',
  value: 300,
  points: null,
  capped: false,
  maximum: null,
  capPeriod: null,
  membership: null,
  sourceUrl: 'https://example.invalid/terms',
  verifiedAt: '2026-12-22T00:00:00',
};
const prime = { ...standard, rate: '5% back', value: 500, membership: 'Amazon Prime' };
const card: CardEstimate = {
  publicId: 'one',
  issuer: 'ICICI Bank',
  name: 'Amazon Pay',
  type: 'Credit',
  nickname: null,
  status: 'Applied',
  estimate: standard,
  withMembership: prime,
};
const ok = (data: unknown) => ({ status: 200, data });
const failed = (status: number) => ({ isAxiosError: true, response: { status } });
const find = (text: string | RegExp) => screen.findByText(text, {}, { timeout: 4000 });
const amount = () => screen.getByLabelText(/Purchase amount/);
const submit = () => screen.getByRole('button', { name: 'Check benefits' });

function open(start = '/benefits') {
  vi.spyOn(session, 'profile').mockResolvedValue({
    fullName: 'Test Shopper',
    email: 'test@example.invalid',
    mobile: '9000000000',
  });
  const api = vi.spyOn(session.protectedApi, 'request').mockResolvedValue(ok(stores));
  const user = userEvent.setup();
  render(
    <Provider store={createAppStore()}>
      <MemoryRouter initialEntries={[start]}>
        <SessionRoutes />
      </MemoryRouter>
    </Provider>,
  );
  return { user, api };
}
async function check(cards: CardEstimate[]) {
  const view = open();
  await find('Purchase amount (₹)');
  view.api.mockResolvedValueOnce(ok(cards));
  await view.user.type(amount(), '10000');
  await view.user.click(submit());
  return view;
}

test('Profile links to card benefits', async () => {
  const { user } = open('/profile');
  await user.click(await find('Check benefits'));
  expect(await screen.findByRole('heading', { name: 'Benefits' })).toBeVisible();
});
test('Shows the current rate and suggests Prime separately', async () => {
  const { api } = await check([card]);
  expect(await screen.findByRole('heading', { name: '₹300' })).toBeVisible();
  expect(screen.getByText(/₹500 with Amazon Prime\. Add it under Memberships/)).toBeVisible();
  expect(api.mock.calls[1]?.[0]).toMatchObject({
    url: 'benefits',
    params: { merchant: 'AMAZON', amount: 10000 },
  });
});
test('Shows caps, unvalued points and missing evidence without inventing money', async () => {
  const capped = {
    ...standard,
    value: 2000,
    capped: true,
    maximum: 2000,
    capPeriod: 'StatementCycle',
  };
  await check([
    { ...card, estimate: capped, withMembership: null },
    {
      ...card,
      publicId: 'two',
      estimate: {
        ...standard,
        value: null,
        points: 50,
        maximum: 10000,
        capPeriod: 'CalendarMonth',
      },
      withMembership: null,
    },
    { ...card, publicId: 'three', status: 'NoVerifiedRate', estimate: null, withMembership: null },
  ]);
  expect(await find(/₹2,000 per statement cycle\. This purchase reaches the limit/)).toBeVisible();
  expect(screen.getByRole('heading', { name: '50 points, value unconfirmed' })).toBeVisible();
  expect(screen.getByText('Limited to 10,000 points per calendar month.')).toBeVisible();
  expect(screen.getByText(/don’t have a verified rate/)).toBeVisible();
});
test('Rejects invalid amounts without a request', async () => {
  const { user, api } = open();
  await find('Purchase amount (₹)');
  for (const value of ['0', '-5', '1e3', '10000001']) {
    await user.clear(amount());
    await user.type(amount(), value);
    await user.click(submit());
    expect(await screen.findByRole('alert')).toHaveTextContent('Enter an amount');
  }
  expect(api).toHaveBeenCalledTimes(1);
});
test('Recovers from a failed check and links to an empty wallet', async () => {
  const { user, api } = open();
  await find('Purchase amount (₹)');
  await user.type(amount(), '100');
  api.mockRejectedValueOnce(failed(503));
  await user.click(submit());
  expect(await find(/Couldn’t check your cards/)).toBeVisible();
  api.mockResolvedValueOnce(ok([]));
  await user.click(submit());
  expect(await find('Add a card')).toHaveAttribute('href', '/cards');
});
