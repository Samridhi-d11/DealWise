import { screen, waitFor, within } from '@testing-library/react';
import { expect, test } from 'vitest';
import { button, failed, find, found, offer, openPage } from './searchTestKit';

const box = () => screen.getByRole('searchbox');

test('A query from home opens search and compares complete totals', async () => {
  const { user, calls } = openPage('/home', ({ url }) => (url === 'search' ? found : []));
  await user.type(await screen.findByRole('searchbox'), 'aster n5 mint 256gb{Enter}');
  // The navigation is a list too, so wait for the result itself.
  const best = (await find('Lowest total')).closest('li') ?? expect.fail('Missing offer');
  expect(within(best).getByText('₹42,048')).toBeVisible();
  expect(within(best).getByText('₹49')).toBeVisible();
  expect(screen.getAllByText('Lowest total')).toHaveLength(1);
  expect(screen.getByText(/they may be out of date/)).toBeVisible();
  const link = within(best).getByRole('link', { name: /View at Flipkart/ });
  expect(link).toHaveAttribute('href', 'https://www.flipkart.com/aster/p/itm1');
  expect(link).toHaveAttribute('rel', 'noreferrer');
  expect(calls.find((call) => call.url === 'search')).toMatchObject({
    url: 'search',
    params: { q: 'aster n5 mint 256gb' },
  });
});
test('Short text never sends a request', async () => {
  const { user, calls } = openPage('/search', () => found);
  await screen.findByRole('searchbox', {}, { timeout: 4000 });
  await user.type(box(), ' ab {Enter}');
  expect(await screen.findByRole('alert')).toHaveTextContent('at least 3 characters');
  expect(calls.some((call) => call.url === 'search')).toBe(false);
});
test('Unclear variants ask for a choice before comparing', async () => {
  const choices = [{ label: 'Mint · 128 GB', query: 'Aster N5 Mint 128 GB' }];
  const { user, calls } = openPage('/search?q=aster', (call) => {
    if (call.url !== 'search') return [];
    return JSON.stringify(call.params).includes('128') ? found : { ...found, offers: [], choices };
  });
  await user.click(await screen.findByRole('button', { name: 'Mint · 128 GB' }, { timeout: 4000 }));
  expect(await find('Lowest total')).toBeVisible();
  expect(calls[1]?.params).toEqual({ q: 'Aster N5 Mint 128 GB' });
  expect(box()).toHaveValue('Aster N5 Mint 128 GB');
});
test('Incomplete offers are listed with a reason and never win', async () => {
  const blank = { ...offer, rank: null, total: null };
  openPage('/search?q=aster', () => ({
    ...found,
    variantId: null,
    hasWinner: false,
    offers: [
      { ...offer, rank: 1 },
      { ...blank, url: 'https://www.croma.com/a/p/1', deliveryCharge: null },
      { ...blank, url: 'https://www.croma.com/a/p/2', price: null },
      { ...blank, url: 'https://www.croma.com/a/p/3', exactVariant: false },
      { ...blank, url: 'https://www.croma.com/a/p/4', availability: 'OutOfStock' },
    ],
  }));
  expect(await find(/there’s no winner yet/)).toBeVisible();
  expect(screen.queryByText('Lowest total')).not.toBeInTheDocument();
  expect(screen.getByText(/delivery charge isn’t confirmed/)).toBeVisible();
  expect(screen.getByText(/current price isn’t confirmed/)).toBeVisible();
  expect(screen.getByText(/exact variant isn’t confirmed/)).toBeVisible();
  expect(screen.getByText(/Out of stock/)).toBeVisible();
});
test('Sample results are labelled and have no store link', async () => {
  openPage('/search?q=aster', () => ({ ...found, variantId: null, isSample: true }));
  expect(await find('Sample data.')).toBeVisible();
  expect(screen.queryByRole('link', { name: /View at/ })).not.toBeInTheDocument();
  expect(screen.queryByText(/they may be out of date/)).toBeNull();
});
test('Failures explain the cause and can be retried', async () => {
  let attempt = 0;
  const { user } = openPage('/search?q=aster', () => {
    attempt += 1;
    if (attempt === 1) return failed(503, 'search_disabled');
    return attempt === 2
      ? failed(503, 'search_unavailable')
      : { ...found, variantId: null, offers: [] };
  });
  expect(await find(/isn’t set up yet/)).toBeVisible();
  await user.click(button('Retry'));
  expect(await find(/couldn’t check stores/)).toBeVisible();
  await user.click(button('Retry'));
  expect(await find(/No matching listing for Aster N5/)).toBeVisible();
});
test('Earlier results are labelled when stores cannot be checked, and can be refreshed', async () => {
  let attempt = 0;
  const { user } = openPage('/search?q=aster', () => {
    attempt += 1;
    return { ...found, variantId: null, isOutdated: attempt === 1 };
  });
  expect(await find('Couldn’t refresh prices.')).toBeVisible();
  expect(screen.getByText(/the results from 22 Dec 2026/)).toBeVisible();
  expect(screen.getByText('Lowest total')).toBeVisible();
  await user.click(button('Try again'));
  await waitFor(() => expect(screen.queryByText('Couldn’t refresh prices.')).toBeNull());
  expect(await find('Lowest total')).toBeVisible();
});

test('A short query from the address bar is explained', async () => {
  openPage('/search?q=ab', () => found);
  expect(await screen.findByText('Enter at least 3 characters.')).toBeVisible();
});
test('A saved product is searched for as saved, and a new search is not', async () => {
  const { user, calls } = openPage('/search?q=aster%20n5&saved=1', () => found);
  await find('Lowest total');
  await user.clear(box());
  await user.type(box(), 'orbit x2{Enter}');
  await find('Lowest total');
  expect(calls.filter((call) => call.url === 'search').map((call) => call.params)).toEqual([
    { q: 'aster n5', saved: true },
    { q: 'orbit x2' },
  ]);
});
