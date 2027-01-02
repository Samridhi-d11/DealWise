import { z } from 'zod';
import { baseApi } from '@/shared/api/baseApi';

// A search reads several stores, so it may take longer than an ordinary request.
const SEARCH_TIMEOUT_MS = 25_000;
const KEPT_SECONDS = 300;

const offer = z.object({
  merchantCode: z.string(),
  merchant: z.string(),
  title: z.string(),
  url: z.url({ protocol: /^https$/ }),
  price: z.number().nullable(),
  deliveryCharge: z.number().nullable(),
  total: z.number().nullable(),
  availability: z.enum(['Unknown', 'InStock', 'OutOfStock']),
  exactVariant: z.boolean(),
  rank: z.number().nullable(),
  rating: z.number().nullable(),
  ratingCount: z.number().nullable(),
});
const result = z.object({
  product: z.string(),
  variant: z.string(),
  variantId: z.string().nullable(),
  isSample: z.boolean(),
  observedAt: z.string(),
  hasWinner: z.boolean(),
  offers: offer.array(),
  choices: z.object({ label: z.string(), query: z.string() }).array(),
  suggestion: z.string().nullable(),
  isOutdated: z.boolean(),
});
export type StoreOffer = z.infer<typeof offer>;
export type SearchResult = z.infer<typeof result>;

const api = baseApi.injectEndpoints({
  endpoints: (build) => ({
    search: build.query<SearchResult, { q: string; saved: boolean }>({
      query: ({ q, saved }) => ({
        url: 'search',
        authenticated: true,
        params: saved ? { q, saved } : { q },
        timeout: SEARCH_TIMEOUT_MS,
      }),
      transformResponse: (value: unknown) => result.parse(value),
      keepUnusedDataFor: KEPT_SECONDS,
    }),
  }),
});
export const { useSearchQuery } = api;

export function searchFailure(error: unknown) {
  if (error && typeof error === 'object') {
    if ('code' in error && error.code === 'search_disabled')
      return 'Product search isn’t set up yet. Add a provider key to start comparing stores.';
    if ('status' in error && error.status === 400)
      return 'Enter a product name, or a supported store link that includes the product name.';
    if ('status' in error && error.status === 429)
      return 'Too many searches. Wait a minute and try again.';
  }
  return 'We couldn’t check stores right now. Please try again.';
}
