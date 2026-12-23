import { screen } from '@testing-library/react';
import { expect, test } from 'vitest';
import { find, openPage } from '@/features/search/pages/searchTestKit';

const offer = {
  store: 'Nykaa',
  seller: 'Hubble',
  discountPercent: 5,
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
  expect(screen.getAllByText('Save about ₹100')).toHaveLength(2);
  expect(screen.getByRole('link', { name: 'Open Hubble for Nykaa' })).toHaveAttribute(
    'href',
    offer.sourceUrl,
  );
});
