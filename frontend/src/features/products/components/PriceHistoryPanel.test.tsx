import { fireEvent, screen, within } from '@testing-library/react';
import { expect, test } from 'vitest';
import { failed, find, found, openPage } from '@/features/search/pages/searchTestKit';
import type { PriceHistory } from '../api/historyApi';
import { buildScale, segments } from './chartScale';

const day = (date: string, price: number) => ({ date, price, merchant: 'Flipkart' });
const days = [
  day('2026-01-10', 47000),
  day('2026-01-20', 46000),
  day('2026-06-01', 40000),
  day('2026-12-22', 42000),
];
const history: PriceHistory = {
  from: '2025-12-22',
  to: '2026-12-22',
  days,
  lowest: days[2]!,
  highest: days[0]!,
  current: days[3]!,
  percentAboveLowest: 5,
  advice: 'Typical',
  isSample: false,
};
const open = (value: PriceHistory | Error) =>
  openPage('/search?q=aster', ({ url }) => (url === 'search' ? found : []), value);
const region = () => within(screen.getByRole('region', { name: 'Price history' }));

test('States coverage, low, high and distance from the low', async () => {
  open(history);
  await find(/not unusually high/);
  expect(
    region().getByText(/seen on 4 days since 10 Jan 2026. Other days are unknown/),
  ).toBeVisible();
  expect(region().getByText('₹40,000 at Flipkart, 1 Jun 2026')).toBeVisible();
  expect(region().getByText('₹47,000 at Flipkart, 10 Jan 2026')).toBeVisible();
  expect(region().getByText('₹42,000 at Flipkart, 5% above lowest')).toBeVisible();
  expect(region().getAllByRole('row', { hidden: true })).toHaveLength(5);
});
test('Made-up history is labelled and gives no advice', async () => {
  open({ ...history, isSample: true });
  await find(/earlier prices here are made up/);
  expect(region().queryByText(/not unusually high/)).toBeNull();
});

test('Pointing at the chart reads out the nearest day', async () => {
  open(history);
  await find(/not unusually high/);
  const plot = document.querySelector('.dw-chart-plot')!;
  plot.getBoundingClientRect = () => ({ left: 0, width: 100 }) as DOMRect;
  fireEvent.pointerMove(plot, { clientX: 44 });
  expect(document.querySelector('.dw-chart-tip')).toHaveTextContent('₹40,000Flipkart, 1 Jun 2026');
  fireEvent.pointerLeave(plot);
  expect(document.querySelector('.dw-chart-tip')).toBeNull();
});
test('One day of history gives no advice and no chart', async () => {
  const only = days[3]!;
  open({
    ...history,
    days: [only],
    lowest: only,
    highest: only,
    percentAboveLowest: 0,
    advice: 'NotEnoughHistory',
  });
  expect(await find(/Not enough history to judge/)).toBeVisible();
  expect(document.querySelector('.dw-chart')).toBeNull();
});
test('A history failure keeps the comparison', async () => {
  open(failed(500));
  expect(await find(/Couldn’t load price history/)).toBeVisible();
  expect(screen.getByText('Lowest total')).toBeVisible();
});
test('The line breaks where nothing was seen, and a flat price still has a scale', () => {
  const { points, ticks } = buildScale(history);
  expect(segments(points).map((group) => group.length)).toEqual([2, 1, 1]);
  expect(points.at(-1)?.x).toBe(100);
  expect(points.every(({ y }) => y >= 0 && y <= 100)).toBe(true);
  expect(ticks.length).toBeLessThanOrEqual(6);
  const flat = buildScale({ ...history, days: [day('2026-01-10', 500), day('2026-01-11', 500)] });
  expect(flat.points.every(({ y }) => Number.isFinite(y))).toBe(true);
});
