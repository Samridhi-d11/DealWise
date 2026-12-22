import { screen, within } from '@testing-library/react';
import { expect, test } from 'vitest';
import { failed, find, found, offer, openPage } from '@/features/search/pages/searchTestKit';
import type { Alternative } from '../api/alternativesApi';

const orbit: Alternative = {
  variantId: 'b',
  product: 'Orbit X2',
  variant: 'Mint · 256 GB',
  merchant: 'Croma',
  total: 39089,
  difference: -2959,
  specification: '12 GB · 256 GB',
  rating: 4.1,
  ratingCount: 12,
};
const open = (alternatives: unknown, result = found) =>
  openPage('/search?q=aster', ({ url }) => {
    if (url === 'search') return result;
    return url.endsWith('/alternatives') ? alternatives : [];
  });

test('Explains why a product is suggested and links to its comparison', async () => {
  open([orbit, { ...orbit, variantId: 'c', product: 'Lumo Z1', difference: 1000, rating: null }]);
  await find('Similar products');
  const region = within(screen.getByRole('region', { name: 'Similar products' }));
  expect(region.getByText('₹2,959 less than this product')).toBeVisible();
  expect(region.getByText('₹1,000 more than this product')).toBeVisible();
  expect(
    region.getByText(/4.1 out of 5 from 12 ratings on Croma. Too few to rely on/),
  ).toBeVisible();
  expect(region.getByRole('link', { name: 'Orbit X2' })).toHaveAttribute(
    'href',
    '/search?q=Orbit%20X2%20Mint%20256%20GB',
  );
});
test('A failed suggestion never disturbs the comparison', async () => {
  open(failed(500));
  await find('Lowest total');
  expect(screen.queryByText('Similar products')).not.toBeInTheDocument();
  expect(screen.queryByRole('alert')).not.toBeInTheDocument();
});
test('Shows each store’s own rating and invents none', async () => {
  open([], {
    ...found,
    offers: [...found.offers, { ...offer, url: 'https://www.amazon.in/dp/2' }],
  });
  expect(await find(/4.4 out of 5 from 5,210 ratings on Flipkart/)).toBeVisible();
  expect(screen.queryByText(/ratings on Amazon/)).not.toBeInTheDocument();
});
