import { z } from 'zod';

// Store savings and list plans describe memberships and price steps in the same way.
export const appliedMembership = z.object({ name: z.string(), applied: z.boolean() });
export const savingStep = z.object({
  kind: z.string(),
  title: z.string(),
  amount: z.number(),
  later: z.boolean(),
  couponCode: z.string().nullable(),
  sourceUrl: z.string().nullable(),
});
export type SavingStep = z.infer<typeof savingStep>;
