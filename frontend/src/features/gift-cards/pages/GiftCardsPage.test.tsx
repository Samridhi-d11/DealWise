import { screen, within } from '@testing-library/react';
import { expect, test } from 'vitest';
import { cheaper, find, found, openPage } from '@/features/search/pages/searchTestKit';

const offer = {
  store: 'Nykaa',
  seller: 'Hubble',
  discountPercent: 5,
  denomination: 100,
  maximumFaceValue: 10000,
  bank: null,
  monthlyLimit: null,
  checkedOn: '2026-12-23T00:00:00Z',
  sourceUrl: 'https://example.invalid/nykaa',
};
const unconfirmed = {
  ...offer,
  store: 'Croma',
  seller: 'GyFTR',
  checkedOn: null,
  sourceUrl: 'https://example.invalid/croma',
};

test('Gift cards show the saving for an amount and flag unconfirmed rates', async () => {
  const { user } = openPage('/gift-cards', () => [unconfirmed, offer]);
  expect(await find('5% off at Hubble')).toBeVisible();
  expect(screen.getByText('Not confirmed. Check the rate on the site.')).toBeVisible();
  await user.type(screen.getByLabelText(/How much are you spending/), '2000');
  expect(screen.getAllByText('Buy ₹2,000, save about ₹100')).toHaveLength(2);
  expect(screen.getByRole('link', { name: 'Open Hubble for Nykaa' })).toHaveAttribute(
    'href',
    offer.sourceUrl,
  );
});

test('Finds a store’s gift card by name and says when there is none', async () => {
  const { user } = openPage('/gift-cards', () => [unconfirmed, offer]);
  const search = await screen.findByLabelText('Find a store');
  await user.type(search, 'nyk');
  expect(screen.getByText('1 store with a gift card discount')).toBeVisible();
  expect(screen.queryByRole('heading', { name: 'Croma' })).not.toBeInTheDocument();
  await user.type(search, 'zz');
  expect(screen.getByText(/No gift card discount found for “nykzz”/)).toBeVisible();
});

test('Shows a long list of stores in parts', async () => {
  const many = Array.from({ length: 30 }, (_, i) => ({
    ...offer,
    store: `Store ${i}`,
    sourceUrl: `https://example.invalid/${i}`,
  }));
  const { user } = openPage('/gift-cards', () => many);
  await user.click(await screen.findByRole('button', { name: 'Show more stores' }));
  expect(screen.getByRole('heading', { name: 'Store 29' })).toBeVisible();
});

test('A saving stops at the seller’s limit', async () => {
  const { user } = openPage('/gift-cards', () => [offer]);
  await user.type(await screen.findByLabelText(/How much are you spending/), '70050');
  expect(screen.getByText('Buy ₹10,000, save about ₹500')).toBeVisible();
});

test('Compare suggests gift cards only for the stores it compares', async () => {
  const flipkart = { ...offer, store: cheaper.merchant, sourceUrl: 'https://example.invalid/fk' };
  openPage('/search?q=aster', ({ url }) => {
    if (url === 'search') return found;
    return url === 'gift-cards' ? [flipkart, offer] : [];
  });
  const tips = within(await screen.findByRole('region', { name: 'Save with a gift card' }));
  expect(tips.getByText('Buy ₹10,000, save about ₹500')).toBeVisible();
  expect(tips.getByRole('link', { name: 'Open Hubble for Flipkart' })).toBeVisible();
  expect(tips.queryByText('Nykaa')).not.toBeInTheDocument();
});

test('A bank card condition and monthly limit are shown and cap the saving', async () => {
  const { user } = openPage('/gift-cards', () => [
    { ...offer, bank: 'HDFC Bank', monthlyLimit: 1000 },
  ]);
  expect(await find(/Needs a HDFC Bank card. Up to ₹1,000 a month./)).toBeVisible();
  await user.type(screen.getByLabelText(/How much are you spending/), '5000');
  expect(screen.getByText('Buy ₹1,000, save about ₹50')).toBeVisible();
});
