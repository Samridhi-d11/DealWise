import { z } from 'zod';
import { baseApi } from '@/shared/api/baseApi';

const option = z.object({
  store: z.string(),
  seller: z.string(),
  discountPercent: z.number().positive(),
  denomination: z.number().positive(),
  maximumFaceValue: z.number().positive(),
  checkedOn: z.string().nullable(),
  sourceUrl: z.url({ protocol: /^https$/ }),
  bank: z.string().nullable(),
  monthlyLimit: z.number().positive().nullable(),
});
export type GiftCardOption = z.infer<typeof option>;

const api = baseApi.injectEndpoints({
  endpoints: (build) => ({
    giftCards: build.query<GiftCardOption[], void>({
      query: () => ({ url: 'gift-cards', authenticated: true }),
      transformResponse: (value: unknown) => option.array().parse(value),
    }),
  }),
});

export const { useGiftCardsQuery } = api;
