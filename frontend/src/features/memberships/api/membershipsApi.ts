import { z } from 'zod';
import { baseApi } from '@/shared/api/baseApi';
import { invalidateOnSuccess } from '@/shared/api/invalidateOnSuccess';
const option = z.object({
  merchantCode: z.string(),
  merchant: z.string(),
  planCode: z.string(),
  plan: z.string(),
  available: z.boolean(),
  saved: z.boolean(),
  expiresOn: z.string().nullable(),
  active: z.boolean(),
});
export type Membership = z.infer<typeof option>;
export function keyOf(item: Membership) {
  return item.merchantCode + '/' + item.planCode;
}
const tags = ['Memberships'] as const;
const list = 'memberships';
type Change = { item: Membership; expiresOn: string | null };
const invalidate = invalidateOnSuccess(tags);
const api = baseApi.enhanceEndpoints({ addTagTypes: tags }).injectEndpoints({
  endpoints: (build) => ({
    memberships: build.query<Membership[], void>({
      query: () => ({ url: list, authenticated: true }),
      transformResponse: (value: unknown) => option.array().parse(value),
      providesTags: tags,
      keepUnusedDataFor: 0,
    }),
    saveMembership: build.mutation<void, Change>({
      query: ({ item, expiresOn }) =>
        item.saved
          ? {
              url: list + '/' + keyOf(item),
              method: 'PUT',
              authenticated: true,
              data: { expiresOn },
            }
          : {
              url: list,
              method: 'POST',
              authenticated: true,
              data: { merchantCode: item.merchantCode, planCode: item.planCode, expiresOn },
            },
      invalidatesTags: invalidate,
    }),
    removeMembership: build.mutation<void, Membership>({
      query: (item) => ({ url: list + '/' + keyOf(item), method: 'DELETE', authenticated: true }),
      invalidatesTags: invalidate,
    }),
  }),
});
export const { useMembershipsQuery, useSaveMembershipMutation, useRemoveMembershipMutation } = api;
export function feedback(error: unknown) {
  if (error && typeof error === 'object' && 'status' in error) {
    if (error.status === 409) return 'Already saved. Close this form and refresh your memberships.';
    if (error.status === 400) return 'Check the membership and expiry date.';
    if (error.status === 404) return 'Membership no longer saved. Refresh this page.';
  }
  return 'Couldn’t save this change. Please try again.';
}
