import { screen, within } from '@testing-library/react';
import { expect, test } from 'vitest';
import { button, failed, find, found, openPage } from '@/features/search/pages/searchTestKit';
import type { Insights } from '../api/insightsApi';

const page = {
  url: 'https://www.amazon.in/dp/B0TEST0001',
  exactVariant: true,
  wasRead: true,
  reviews: null,
  offers: [],
};
const insights: Insights = {
  isSample: false,
  checkedAt: '2026-12-24T06:30:00Z',
  stores: [
    {
      ...page,
      merchant: 'Amazon',
      reviews: {
        summary: 'Buyers like the battery.',
        writtenByAi: true,
        topics: [
          { name: 'Battery', sentiment: 'Positive', mentions: 1200, quote: 'Lasts all day' },
          { name: 'Camera', sentiment: 'Negative', mentions: null, quote: null },
        ],
        buyerReviews: [],
      },
      offers: [
        {
          kind: 'Coupon',
          title: '₹250 off',
          code: 'SAVE250',
          saving: 250,
          minimumOrder: 5000,
          evidence: '₹250 off with SAVE250',
        },
      ],
    },
    { ...page, exactVariant: false, merchant: 'Croma', url: 'https://www.croma.com/a/p/1' },
    { ...page, merchant: 'Myntra', url: 'https://www.myntra.com/a/1/buy', wasRead: false },
  ],
};
const start = (...answers: unknown[]) =>
  openPage('/search?q=aster', ({ url }) => {
    if (url === 'search') return found;
    return url.endsWith('/insights') ? answers.shift() : [];
  });

test('Reads store pages only when asked and marks offers as unchecked', async () => {
  const { user, calls } = start(insights);
  await find('Reviews and store offers');
  const asked = () => calls.filter((call) => call.url.endsWith('/insights')).length;
  expect(asked()).toBe(0);
  await user.click(button('Check reviews and offers'));
  const amazon = within((await screen.findByRole('heading', { name: 'Amazon' })).closest('li')!);
  expect(amazon.getByText(/Buyers like the battery\./)).toHaveTextContent('topics AI found');
  expect(amazon.getByText('Battery').closest('li')).toHaveTextContent('Liked in 1,200 reviews');
  expect(amazon.getByText('Camera').closest('li')).toHaveTextContent('Camera: Disliked');
  expect(amazon.getByText('SAVE250').closest('li')).toHaveTextContent('On orders from ₹5,000.');
  expect(screen.getByText(/hasn’t checked the terms of these offers/)).toBeVisible();
  const croma = within(screen.getByRole('heading', { name: 'Croma' }).closest('li')!);
  expect(croma.getByText('Couldn’t read reviews here.')).toBeVisible();
  expect(croma.getByText(/may be for another colour/)).toBeVisible();
  expect(amazon.queryByText(/may be for another colour/)).not.toBeInTheDocument();
  expect(screen.getByText('Couldn’t read: Myntra.')).toBeVisible();
  expect(asked()).toBe(1);
});
test('Shows buyer reviews when the store has no summary', async () => {
  const reviews = {
    summary: null,
    writtenByAi: false,
    topics: [],
    buyerReviews: [
      { stars: 5, text: 'Clear sound' },
      { stars: null, text: 'Stopped working' },
    ],
  };
  const { user } = start({ ...insights, stores: [{ ...page, merchant: 'Amazon', reviews }] });
  await find('Reviews and store offers');
  await user.click(button('Check reviews and offers'));
  expect((await find('Clear sound')).closest('li')).toHaveTextContent('5 out of 5 stars');
  expect(screen.getByText('Stopped working').closest('li')).not.toHaveTextContent('stars');
  expect(screen.queryByText('Couldn’t read reviews here.')).not.toBeInTheDocument();
});
test('Explains missing setup and allows another try', async () => {
  const { user } = start(failed(503, 'insights_disabled'), { ...insights, stores: [] });
  await find('Reviews and store offers');
  await user.click(button('Check reviews and offers'));
  expect(await find('Reading reviews and offers isn’t set up yet.')).toBeVisible();
  await user.click(button('Check reviews and offers'));
  expect(await find('No store page to read for this product yet.')).toBeVisible();
});
