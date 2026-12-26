import { z } from 'zod';
import { baseApi } from '@/shared/api/baseApi';

const total = z.object({
  merchants: z.string().array(),
  payable: z.number(),
  later: z.number(),
  effective: z.number(),
  withinBudget: z.boolean(),
  deliveryConfirmed: z.boolean(),
});
const order = z.object({
  merchant: z.string(),
  goods: z.number(),
  delivery: z.number(),
  payable: z.number(),
  effective: z.number(),
  memberships: z.object({ name: z.string(), applied: z.boolean() }).array(),
  card: z.string().nullable(),
  unvaluedPoints: z.number().nullable(),
  deliveryConfirmed: z.boolean(),
  items: z
    .object({
      product: z.string(),
      variant: z.string(),
      quantity: z.number(),
      unitPrice: z.number(),
      url: z.url({ protocol: /^https$/ }),
    })
    .array(),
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
const plan = z.object({
  best: total.nullable(),
  oneStore: total.nullable(),
  isExact: z.boolean(),
  sharedLimit: z.boolean(),
  orders: order.array(),
  unpriced: z.object({ variantId: z.string(), product: z.string(), variant: z.string() }).array(),
});
export type Plan = z.infer<typeof plan>;
export type PlanTotal = z.infer<typeof total>;
export type PlannedOrder = z.infer<typeof order>;

const api = baseApi.enhanceEndpoints({ addTagTypes: ['Lists'] }).injectEndpoints({
  endpoints: (build) => ({
    plan: build.query<Plan, string>({
      query: (id) => ({ url: `lists/${id}/plan`, authenticated: true, timeout: 20000 }),
      transformResponse: (value: unknown) => plan.parse(value),
      providesTags: ['Lists'],
      keepUnusedDataFor: 0,
    }),
  }),
});
export const { usePlanQuery } = api;
