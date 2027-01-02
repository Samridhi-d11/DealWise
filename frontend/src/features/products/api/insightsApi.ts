import { z } from 'zod';
import { baseApi } from '@/shared/api/baseApi';

// The server reads whole store pages before it answers.
const INSIGHTS_TIMEOUT_MS = 45_000;
const KEPT_SECONDS = 300;

const topic = z.object({
  name: z.string(),
  sentiment: z.enum(['Positive', 'Mixed', 'Negative']),
  mentions: z.number().nullable(),
  quote: z.string().nullable(),
});
const buyerReview = z.object({ stars: z.number().nullable(), text: z.string() });
const offer = z.object({
  kind: z.enum(['Coupon', 'Bank', 'Promotion']),
  title: z.string(),
  code: z.string().nullable(),
  saving: z.number().nullable(),
  minimumOrder: z.number().nullable(),
  evidence: z.string(),
});
const store = z.object({
  merchant: z.string(),
  url: z.url({ protocol: /^https$/ }),
  exactVariant: z.boolean(),
  wasRead: z.boolean(),
  reviews: z
    .object({
      summary: z.string().nullable(),
      writtenByAi: z.boolean(),
      topics: topic.array(),
      buyerReviews: buyerReview.array(),
    })
    .nullable(),
  offers: offer.array(),
});
const insights = z.object({ isSample: z.boolean(), checkedAt: z.string(), stores: store.array() });
export type FoundOffer = z.infer<typeof offer>;
export type ReviewTopic = z.infer<typeof topic>;
export type BuyerReview = z.infer<typeof buyerReview>;
export type StoreInsight = z.infer<typeof store>;
export type Insights = z.infer<typeof insights>;

const api = baseApi.injectEndpoints({
  endpoints: (build) => ({
    insights: build.query<Insights, string>({
      query: (variant) => ({
        url: `products/${variant}/insights`,
        authenticated: true,
        timeout: INSIGHTS_TIMEOUT_MS,
      }),
      transformResponse: (value: unknown) => insights.parse(value),
      keepUnusedDataFor: KEPT_SECONDS,
    }),
  }),
});
export const { useLazyInsightsQuery } = api;

export function insightsFailure(error: unknown) {
  if (error && typeof error === 'object') {
    if ('code' in error && error.code === 'insights_disabled')
      return 'Reading reviews and offers isn’t set up yet.';
    if ('status' in error && error.status === 429)
      return 'Too many checks. Wait a minute and try again.';
  }
  return 'Couldn’t read the store pages. Please try again.';
}
