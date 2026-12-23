import { sessionExpired } from '@/features/authentication/sessionSlice';
import axios, { type AxiosError, type AxiosRequestConfig } from 'axios';
import { createApi, type BaseQueryFn } from '@reduxjs/toolkit/query/react';
import { httpClient } from './httpClient';

interface ApiFailure {
  code?: string;
  status: number | 'NETWORK' | 'TIMEOUT' | 'INVALID_RESPONSE';
}

type Request = Pick<AxiosRequestConfig, 'method' | 'params' | 'data' | 'timeout'> & {
  url: string;
  authenticated?: boolean;
};

function errorStatus(error: AxiosError): ApiFailure['status'] {
  return error.response?.status ?? (error.code === 'ECONNABORTED' ? 'TIMEOUT' : 'NETWORK');
}

function failure(status: ApiFailure['status'], body: unknown): ApiFailure {
  if (body && typeof body === 'object' && 'code' in body && typeof body.code === 'string') {
    return { status, code: body.code };
  }
  return { status };
}

const axiosQuery: BaseQueryFn<Request, unknown, ApiFailure> = async (
  { authenticated, ...request },
  { signal, dispatch },
) => {
  try {
    const client = authenticated
      ? (await import('@/features/authentication/api/session')).protectedApi
      : httpClient;
    const response = await client.request<unknown>({ ...request, signal });
    return { data: response.data, meta: { status: response.status } };
  } catch (error) {
    if (!axios.isAxiosError(error)) throw error;
    const status = errorStatus(error);
    if (authenticated && status === 401) dispatch(sessionExpired());
    return { error: failure(status, error.response?.data) };
  }
};

export const baseApi = createApi({
  reducerPath: 'dealwiseApi',
  baseQuery: axiosQuery,
  endpoints: () => ({}),
});
