import { z } from 'zod';
import { baseApi } from '@/shared/api/baseApi';
import { invalidateOnSuccess } from '@/shared/api/invalidateOnSuccess';

const keys = { issuerCode: z.string(), productCode: z.string() };
const product = z.object({
  ...keys,
  issuer: z.string(),
  name: z.string(),
  type: z.enum(['Credit', 'Debit']),
});
const saved = z.object({
  ...keys,
  publicId: z.string(),
  networkCode: z.string().nullable(),
  nickname: z.string().nullable(),
});
const catalog = z.object({ products: z.array(product), saved: z.array(saved) });
export type Product = z.infer<typeof product>;
export type Catalog = z.infer<typeof catalog>;
export type Saved = z.infer<typeof saved>;
type Save = { id: string | undefined; data: Omit<Saved, 'publicId'> };
const tags = ['MyCards'] as const;
const invalidate = invalidateOnSuccess(tags);
const cardsApi = baseApi.enhanceEndpoints({ addTagTypes: tags }).injectEndpoints({
  endpoints: (build) => ({
    myCards: build.query<Catalog, void>({
      query: () => ({ url: 'cards', authenticated: true }),
      transformResponse: (value: unknown) => catalog.parse(value),
      providesTags: tags,
      keepUnusedDataFor: 0,
    }),
    saveCard: build.mutation<void, Save>({
      query: ({ id, data }) => ({
        url: id ? 'cards/' + id : 'cards',
        method: id ? 'PUT' : 'POST',
        authenticated: true,
        data,
      }),
      invalidatesTags: invalidate,
    }),
    removeCard: build.mutation<void, string>({
      query: (id) => ({ url: 'cards/' + id, method: 'DELETE', authenticated: true }),
      invalidatesTags: invalidate,
    }),
  }),
});
export const { useMyCardsQuery, useSaveCardMutation, useRemoveCardMutation } = cardsApi;
export function productKey(item: Product | Saved) {
  return item.issuerCode + '/' + item.productCode;
}
export function findProduct(products: Product[], card: Saved) {
  return products.find((item) => productKey(item) === productKey(card));
}
const NETWORK_NAMES = new Map([
  ['RUPAY', 'RuPay'],
  ['VISA', 'Visa'],
  ['MASTERCARD', 'Mastercard'],
]);

export function networkName(code: string) {
  return NETWORK_NAMES.get(code) ?? code;
}
export function failure(error: unknown) {
  if (error && typeof error === 'object' && 'status' in error) {
    if (error.status === 409) return 'You already saved this card.';
    if (error.status === 404) return 'This card has been removed. Close and refresh.';
    if (error.status === 400) return 'Check your card selection and nickname.';
  }
  return 'We couldn’t save this change. Please try again.';
}
