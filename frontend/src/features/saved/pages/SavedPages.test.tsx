import { screen } from '@testing-library/react';
import { expect, test } from 'vitest';
import { button, failed, find, found, openPage } from '@/features/search/pages/searchTestKit';

const entry = {
  variantId: found.variantId!,
  product: 'Aster N5',
  variant: 'Mint · 256 GB',
  total: 42048,
  merchant: 'Flipkart',
  observedAt: '2026-12-22T06:30:00Z',
  deliveryConfirmed: true,
};
const search = { id: 'a1', query: 'aster n5', searchedAt: '2026-12-22T06:30:00Z' };

test('Saves a compared product to the wishlist and removes it again', async () => {
  let saved = false;
  const { user, calls } = openPage('/search?q=aster', ({ url, method }) => {
    if (method) {
      saved = method === 'PUT';
      return undefined;
    }
    if (url === 'search') return found;
    return url === 'wishlist' && saved ? [entry] : [];
  });
  await user.click(await screen.findByRole('button', { name: 'Save to wishlist' }));
  await user.click(await screen.findByRole('button', { name: 'In wishlist', pressed: true }));
  expect(await screen.findByRole('button', { name: 'Save to wishlist' })).toBeVisible();
  expect(calls.filter((call) => call.method).map((call) => [call.method, call.url])).toEqual([
    ['PUT', `wishlist/${found.variantId}`],
    ['DELETE', `wishlist/${found.variantId}`],
  ]);
});
test('Wishlist reopens the exact variant and never shows an old price', async () => {
  openPage('/wishlist', () => [
    entry,
    {
      ...entry,
      variantId: 'b',
      product: 'Orbit X2',
      total: null,
      merchant: null,
      observedAt: null,
    },
    { ...entry, variantId: 'c', product: 'Pebble Buds 2', deliveryConfirmed: false },
  ]);
  expect(await screen.findByRole('link', { name: 'Aster N5' })).toHaveAttribute(
    'href',
    '/search?q=Aster%20N5%20Mint%20256%20GB&saved=1',
  );
  expect(screen.getByText(/₹42,048 at Flipkart, seen 22 Dec 2026, 12:00/)).toBeVisible();
  expect(screen.getByText('No price from the last 24 hours')).toBeVisible();
  expect(screen.getByText(/₹42,048 before delivery at Flipkart/)).toBeVisible();
});
test('Wishlist recovers from a failed load', async () => {
  let attempts = 0;
  const { user } = openPage('/wishlist', () => ((attempts += 1) === 1 ? failed(500) : []));
  await find(/Couldn’t load your wishlist/);
  await user.click(button('Retry'));
  expect(await find(/Nothing saved yet/)).toBeVisible();
});
test('History reopens, removes one search and clears the rest after confirmation', async () => {
  let entries = [search, { ...search, id: 'b2', query: 'orbit & x2' }];
  const { user, calls } = openPage('/history', ({ url, method }) => {
    if (!method) return entries;
    entries = url === 'history' ? [] : entries.filter((item) => !url.endsWith(item.id));
    return undefined;
  });
  expect(await screen.findByRole('link', { name: 'orbit & x2' })).toHaveAttribute(
    'href',
    '/search?q=orbit%20%26%20x2',
  );
  await user.click(button('Remove search aster n5'));
  await user.click(button('Clear history'));
  expect(calls.filter((call) => call.method).map((call) => call.url)).toEqual(['history/a1']);
  await user.click(button('Clear all searches'));
  expect(await find('No searches yet.')).toBeVisible();
});
