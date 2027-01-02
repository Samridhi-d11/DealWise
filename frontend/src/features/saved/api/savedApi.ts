import { z } from 'zod';
import { baseApi } from '@/shared/api/baseApi';

const entry = z.object({
  variantId: z.string(),
  product: z.string(),
  variant: z.string(),
  total: z.number().nullable(),
  merchant: z.string().nullable(),
  observedAt: z.string().nullable(),
  deliveryConfirmed: z.boolean(),
});
const search = z.object({ id: z.string(), query: z.string(), searchedAt: z.string() });
export type WishlistEntry = z.infer<typeof entry>;
export type HistoryEntry = z.infer<typeof search>;

const api = baseApi.enhanceEndpoints({ addTagTypes: ['Wishlist', 'History'] }).injectEndpoints({
  endpoints: (build) => ({
    wishlist: build.query<WishlistEntry[], void>({
      query: () => ({ url: 'wishlist', authenticated: true }),
      transformResponse: (value: unknown) => entry.array().parse(value),
      providesTags: ['Wishlist'],
    }),
    setWishlist: build.mutation<void, { variant: string; saved: boolean }>({
      query: ({ variant, saved }) => ({
        url: `wishlist/${variant}`,
        method: saved ? 'PUT' : 'DELETE',
        authenticated: true,
      }),
      // A failed change can mean another tab was first, so refresh either way.
      invalidatesTags: ['Wishlist'],
    }),
    history: build.query<HistoryEntry[], void>({
      query: () => ({ url: 'history', authenticated: true }),
      transformResponse: (value: unknown) => search.array().parse(value),
      providesTags: ['History'],
      keepUnusedDataFor: 0,
    }),
    // Without an id every search is removed.
    removeHistory: build.mutation<void, string | undefined>({
      query: (id) => ({
        url: id ? `history/${id}` : 'history',
        method: 'DELETE',
        authenticated: true,
      }),
      invalidatesTags: ['History'],
    }),
  }),
});
export const {
  useWishlistQuery,
  useSetWishlistMutation,
  useHistoryQuery,
  useRemoveHistoryMutation,
} = api;
