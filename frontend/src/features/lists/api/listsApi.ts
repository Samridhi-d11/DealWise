import { z } from 'zod';
import { baseApi } from '@/shared/api/baseApi';
import { invalidateOnSuccess } from '@/shared/api/invalidateOnSuccess';

const summary = z.object({
  id: z.string(),
  name: z.string(),
  budget: z.number().nullable(),
  items: z.number(),
});
const item = z.object({
  variantId: z.string(),
  product: z.string(),
  variant: z.string(),
  quantity: z.number(),
});
const details = summary.extend({ items: item.array() });
export type ListSummary = z.infer<typeof summary>;
export type ListItem = z.infer<typeof item>;
type ListDetails = z.infer<typeof details>;
export type ListInput = Pick<ListSummary, 'name' | 'budget'>;
type ItemChange = { list: string; variantId: string; quantity: number };

const tags = ['Lists'] as const;
const invalidate = invalidateOnSuccess(tags);
const send = (method: string, url: string, data?: unknown) => ({
  url: `lists${url}`,
  method,
  authenticated: true,
  data,
});

const lists = baseApi.enhanceEndpoints({ addTagTypes: tags }).injectEndpoints({
  endpoints: (build) => ({
    lists: build.query<ListSummary[], void>({
      query: () => ({ url: 'lists', authenticated: true }),
      transformResponse: (value: unknown) => summary.array().parse(value),
      providesTags: tags,
    }),
    list: build.query<ListDetails, string>({
      query: (id) => ({ url: `lists/${id}`, authenticated: true }),
      transformResponse: (value: unknown) => details.parse(value),
      providesTags: tags,
      keepUnusedDataFor: 0,
    }),
    saveList: build.mutation<void, ListInput & { id?: string | undefined }>({
      query: ({ id, ...input }) => (id ? send('PUT', `/${id}`, input) : send('POST', '', input)),
      invalidatesTags: invalidate,
    }),
    deleteList: build.mutation<void, string>({
      query: (id) => send('DELETE', `/${id}`),
      invalidatesTags: invalidate,
    }),
  }),
});
const items = lists.injectEndpoints({
  endpoints: (build) => ({
    addItem: build.mutation<void, ItemChange>({
      query: ({ list, ...data }) => send('POST', `/${list}/items`, data),
      invalidatesTags: invalidate,
    }),
    changeItem: build.mutation<void, ItemChange>({
      query: ({ list, variantId, quantity }) =>
        send('PUT', `/${list}/items/${variantId}`, { quantity }),
      invalidatesTags: invalidate,
    }),
    removeItem: build.mutation<void, Omit<ItemChange, 'quantity'>>({
      query: ({ list, variantId }) => send('DELETE', `/${list}/items/${variantId}`),
      invalidatesTags: invalidate,
    }),
  }),
});
export const { useListsQuery, useListQuery, useSaveListMutation, useDeleteListMutation } = lists;
export const { useAddItemMutation, useChangeItemMutation, useRemoveItemMutation } = items;
