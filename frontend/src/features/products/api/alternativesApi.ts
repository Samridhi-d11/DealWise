import { z } from 'zod';
import { baseApi } from '@/shared/api/baseApi';

const alternative = z.object({
  variantId: z.string(),
  product: z.string(),
  variant: z.string(),
  merchant: z.string(),
  total: z.number(),
  difference: z.number(),
  specification: z.string(),
  rating: z.number().nullable(),
  ratingCount: z.number().nullable(),
});
export type Alternative = z.infer<typeof alternative>;

const api = baseApi.injectEndpoints({
  endpoints: (build) => ({
    alternatives: build.query<Alternative[], string>({
      query: (variant) => ({ url: `products/${variant}/alternatives`, authenticated: true }),
      transformResponse: (value: unknown) => alternative.array().parse(value),
      keepUnusedDataFor: 0,
    }),
  }),
});
export const { useAlternativesQuery } = api;
