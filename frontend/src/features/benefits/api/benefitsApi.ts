import { z } from 'zod';
import { baseApi } from '@/shared/api/baseApi';

const rate = z.object({
  rate: z.string(),
  value: z.number().nullable(),
  points: z.number().nullable(),
  capped: z.boolean(),
  maximum: z.number().nullable(),
  capPeriod: z.string().nullable(),
  membership: z.string().nullable(),
  sourceUrl: z.url({ protocol: /^https$/ }),
  verifiedAt: z.string(),
});
const estimate = z.object({
  publicId: z.string(),
  issuer: z.string(),
  name: z.string(),
  type: z.string(),
  nickname: z.string().nullable(),
  status: z.enum(['Applied', 'NoVerifiedRate', 'Ambiguous']),
  estimate: rate.nullable(),
  withMembership: rate.nullable(),
});
const merchant = z.object({ code: z.string(), name: z.string() });
export type Rate = z.infer<typeof rate>;
export type CardEstimate = z.infer<typeof estimate>;
export type Merchant = z.infer<typeof merchant>;
export type BenefitQuery = { merchant: string; amount: number };

const api = baseApi.injectEndpoints({
  endpoints: (build) => ({
    merchants: build.query<Merchant[], void>({
      query: () => ({ url: 'merchants', authenticated: true }),
      transformResponse: (value: unknown) => merchant.array().parse(value),
    }),
    benefits: build.query<CardEstimate[], BenefitQuery>({
      query: (params) => ({ url: 'benefits', authenticated: true, params }),
      transformResponse: (value: unknown) => estimate.array().parse(value),
      keepUnusedDataFor: 0,
    }),
  }),
});
export const { useMerchantsQuery, useLazyBenefitsQuery } = api;
