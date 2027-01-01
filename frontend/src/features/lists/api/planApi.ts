import { z } from 'zod';
import { baseApi } from '@/shared/api/baseApi';
import { appliedMembership, savingStep } from '@/shared/api/savingSchema';

// Trying store combinations for a long list takes longer than an ordinary request.
const PLAN_TIMEOUT_MS = 20_000;

const total = z.object({
  merchants: z.string().array(),
  payable: z.number(),
  later: z.number(),
  effective: z.number(),
  // Null when the known costs fit but a delivery charge is missing.
  withinBudget: z.boolean().nullable(),
  deliveryConfirmed: z.boolean(),
});
const order = z.object({
  merchant: z.string(),
  goods: z.number(),
  delivery: z.number(),
  payable: z.number(),
  effective: z.number(),
  memberships: appliedMembership.array(),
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
  steps: savingStep.array(),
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
      query: (id) => ({ url: `lists/${id}/plan`, authenticated: true, timeout: PLAN_TIMEOUT_MS }),
      transformResponse: (value: unknown) => plan.parse(value),
      providesTags: ['Lists'],
      keepUnusedDataFor: 0,
    }),
  }),
});
export const { usePlanQuery } = api;
