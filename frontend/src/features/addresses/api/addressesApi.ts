import { baseApi } from '@/shared/api/baseApi';
import { invalidateOnSuccess } from '@/shared/api/invalidateOnSuccess';
import { address, type Address, type AddressInput } from '../types/address';

type Save = { id: string; data: AddressInput } | { data: AddressInput & { makeDefault: boolean } };
type Remove = { id: string; replacementId?: string };
const list = 'addresses';
const tags = ['AddressList'] as const;
const invalidate = invalidateOnSuccess(tags);
const addressesApi = baseApi.enhanceEndpoints({ addTagTypes: tags }).injectEndpoints({
  endpoints: (build) => ({
    getAddresses: build.query<Address[], void>({
      query: () => ({ url: list, authenticated: true }),
      transformResponse: (value: unknown) => address.array().parse(value),
      providesTags: tags,
      keepUnusedDataFor: 0,
    }),
    saveAddress: build.mutation<Address, Save>({
      query: (input) =>
        'id' in input
          ? { url: list + '/' + input.id, method: 'PUT', data: input.data, authenticated: true }
          : { url: list, method: 'POST', data: input.data, authenticated: true },
      transformResponse: (value: unknown) => address.parse(value),
      invalidatesTags: invalidate,
    }),
    selectDefault: build.mutation<void, string>({
      query: (id) => ({ url: list + '/' + id + '/default', method: 'PATCH', authenticated: true }),
      invalidatesTags: invalidate,
    }),
    deleteAddress: build.mutation<void, Remove>({
      query: ({ id, replacementId }) => ({
        url: list + '/' + id,
        method: 'DELETE',
        params: { replacementId },
        authenticated: true,
      }),
      invalidatesTags: invalidate,
    }),
  }),
});
export const {
  useGetAddressesQuery,
  useSaveAddressMutation,
  useSelectDefaultMutation,
  useDeleteAddressMutation,
} = addressesApi;
