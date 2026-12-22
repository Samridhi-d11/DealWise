import { z } from 'zod';
import { baseApi } from '@/shared/api/baseApi';

const day = z.object({ date: z.string(), price: z.number(), merchant: z.string() });
const history = z.object({
  from: z.string(),
  to: z.string(),
  days: day.array(),
  lowest: day.nullable(),
  highest: day.nullable(),
  current: day.nullable(),
  percentAboveLowest: z.number().nullable(),
  advice: z.enum(['NotEnoughHistory', 'NoCurrentPrice', 'NearLowest', 'Typical', 'High']),
  isSample: z.boolean(),
});
export type DayPrice = z.infer<typeof day>;
export type PriceHistory = z.infer<typeof history>;

const api = baseApi.injectEndpoints({
  endpoints: (build) => ({
    priceHistory: build.query<PriceHistory, string>({
      query: (variant) => ({ url: `products/${variant}/history`, authenticated: true }),
      transformResponse: (value: unknown) => history.parse(value),
      keepUnusedDataFor: 0,
    }),
  }),
});
export const { usePriceHistoryQuery } = api;
