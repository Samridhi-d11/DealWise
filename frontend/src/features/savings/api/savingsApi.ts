import { z } from 'zod';
import { baseApi } from '@/shared/api/baseApi';

const store = z.object({
  merchant: z.string(),
  url: z.url({ protocol: /^https$/ }),
  listed: z.number(),
  delivery: z.number().nullable(),
  payable: z.number(),
  later: z.number(),
  effective: z.number(),
  card: z.string().nullable(),
  unvaluedPoints: z.number().nullable(),
  memberships: z.object({ name: z.string(), applied: z.boolean() }).array(),
  steps: z
    .object({
      kind: z.string(),
      title: z.string(),
      amount: z.number(),
      later: z.boolean(),
      couponCode: z.string().nullable(),
      sourceUrl: z.string().nullable(),
    })
    .array(),
});
export type StoreSaving = z.infer<typeof store>;

const api = baseApi.injectEndpoints({
  endpoints: (build) => ({
    savings: build.query<StoreSaving[], string>({
      query: (variant) => ({ url: `savings/${variant}`, authenticated: true }),
      transformResponse: (value: unknown) => store.array().parse(value),
      // Saved cards and memberships change the answer, so never reuse an old one.
      keepUnusedDataFor: 0,
    }),
  }),
});
export const { useSavingsQuery } = api;
