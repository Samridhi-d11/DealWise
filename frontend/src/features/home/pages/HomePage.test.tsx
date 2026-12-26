import { screen, within } from '@testing-library/react';
import { expect, test } from 'vitest';
import { failed, find, openPage } from '@/features/search/pages/searchTestKit';

const card = { issuerCode: 'ICICI', productCode: 'AMAZON_PAY' };
const data: Record<string, unknown> = {
  cards: {
    products: [{ ...card, issuer: 'ICICI Bank', name: 'Amazon Pay', type: 'Credit' }],
    saved: [{ ...card, publicId: 'c1', networkCode: null, nickname: null }],
  },
  memberships: [],
  lists: [{ id: 'l1', name: 'Festival', budget: 50000, items: 2 }],
  wishlist: [
    {
      variantId: 'v1',
      product: 'Aster N5',
      variant: 'Mint',
      total: 42048,
      merchant: 'Flipkart',
      observedAt: '2026-12-22T06:30:00Z',
      deliveryConfirmed: true,
    },
  ],
};
const region = (name: string) => within(screen.getByRole('region', { name }));

test('Home shows saved cards, lists, wishlist prices and the next setup step', async () => {
  openPage('/home', ({ url }) => data[url]);
  expect(await find('Amazon Pay')).toBeVisible();
  expect(await find('2 of 3 done')).toBeVisible();
  expect(screen.getByRole('link', { name: 'Add a membership' })).toHaveAttribute(
    'href',
    '/memberships',
  );
  expect(screen.queryByRole('link', { name: 'Save a card' })).not.toBeInTheDocument();
  expect(region('Your lists').getByText('₹50,000')).toBeVisible();
  expect(region('Your wishlist').getByText('₹42,048')).toBeVisible();
});
test('One failed tile leaves the rest of home usable', async () => {
  openPage('/home', ({ url }) => (url === 'lists' ? failed(500) : data[url]));
  expect(await find('Not available right now.')).toBeVisible();
  expect(region('Your wishlist').getByRole('link', { name: 'Aster N5' })).toBeVisible();
  expect(screen.getByRole('searchbox')).toBeEnabled();
});
