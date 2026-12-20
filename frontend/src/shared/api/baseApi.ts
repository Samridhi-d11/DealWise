import axios, { type AxiosRequestConfig } from 'axios';
import { createApi, type BaseQueryFn } from '@reduxjs/toolkit/query/react';
import { httpClient } from './httpClient';

interface ApiFailure {
  status: number | 'NETWORK' | 'TIMEOUT' | 'INVALID_RESPONSE';
}

type Request = Pick<AxiosRequestConfig, 'method' | 'params' | 'data'> & { url: string };

const axiosQuery: BaseQueryFn<Request, unknown, ApiFailure> = async (request, { signal }) => {
  try {
    const response = await httpClient.request<unknown>({ ...request, signal });
    return { data: response.data, meta: { status: response.status } };
  } catch (error) {
    if (!axios.isAxiosError(error)) throw error;
    const status =
      error.response?.status ?? (error.code === 'ECONNABORTED' ? 'TIMEOUT' : 'NETWORK');
    return { error: { status } };
  }
};

export const baseApi = createApi({
  reducerPath: 'dealwiseApi',
  baseQuery: axiosQuery,
  endpoints: () => ({}),
});
