import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { Provider } from 'react-redux';
import { MemoryRouter } from 'react-router-dom';
import { vi } from 'vitest';
import { createAppStore } from '@/app/store/store';
import SessionRoutes from '@/features/authentication/SessionRoutes';
import * as session from '@/features/authentication/api/session';
import type { PriceHistory } from '@/features/products/api/historyApi';
import type { SearchResult, StoreOffer } from '../api/searchApi';

type Call = { url: string; method?: string; params?: unknown; data?: unknown };
type Route = (call: Call) => unknown;

export const failed = (status: number, code?: string) =>
  Object.assign(new Error('fixture'), { isAxiosError: true, response: { status, data: { code } } });
export const offer: StoreOffer = {
  merchantCode: 'AMAZON',
  merchant: 'Amazon',
  title: 'Aster N5 Mint 256 GB',
  url: 'https://www.amazon.in/dp/B0TEST0001',
  price: 42999,
  deliveryCharge: 0,
  total: 42999,
  availability: 'InStock',
  exactVariant: true,
  rank: 2,
  rating: null,
  ratingCount: null,
};
export const cheaper: StoreOffer = {
  ...offer,
  merchantCode: 'FLIPKART',
  merchant: 'Flipkart',
  url: 'https://www.flipkart.com/aster/p/itm1',
  price: 41999,
  deliveryCharge: 49,
  total: 42048,
  rank: 1,
  rating: 4.4,
  ratingCount: 5210,
};
export const found: SearchResult = {
  product: 'Aster N5',
  variant: 'Mint · 256 GB',
  variantId: '7f7f4f6e-0c1f-4d7a-9a53-2f6b1f4dbb01',
  isSample: false,
  observedAt: '2026-12-22T06:30:00',
  hasWinner: true,
  offers: [cheaper, offer],
  choices: [],
  suggestion: null,
  isOutdated: false,
};

const noHistory: PriceHistory = {
  from: '2025-12-22',
  to: '2026-12-22',
  days: [],
  lowest: null,
  highest: null,
  current: null,
  percentAboveLowest: null,
  advice: 'NotEnoughHistory',
  isSample: false,
};

// Answers each request by its address, so pages can load several resources in any order.
const answer = (call: Call, respond: Route) => {
  const data = respond(call);
  // Tests that do not mention gift cards answer that address with something else.
  const known = Array.isArray(data) && data.every((row) => 'seller' in (row as object));
  return call.url === 'gift-cards' && !known ? [] : data;
};

export function openPage(path: string, respond: Route, respondHistory?: PriceHistory | Error) {
  vi.spyOn(session, 'profile').mockResolvedValue({
    fullName: 'Test Shopper',
    email: 'test@example.invalid',
    mobile: '9000000000',
  });
  const calls: Call[] = [];
  vi.spyOn(session.protectedApi, 'request').mockImplementation((config) => {
    const call = config as Call;
    calls.push(call);
    const data = call.url.endsWith('/history')
      ? (respondHistory ?? noHistory)
      : answer(call, respond);
    return data instanceof Error
      ? Promise.reject(data)
      : Promise.resolve({ status: data === undefined ? 204 : 200, data: data ?? '' });
  });
  render(
    <Provider store={createAppStore()}>
      <MemoryRouter initialEntries={[path]}>
        <SessionRoutes />
      </MemoryRouter>
    </Provider>,
  );
  return { user: userEvent.setup(), calls };
}
export const find = (text: string | RegExp) => screen.findByText(text, {}, { timeout: 4000 });
export const button = (name: string | RegExp) => screen.getByRole('button', { name });
