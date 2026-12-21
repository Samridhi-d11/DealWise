import axios, { isAxiosError } from 'axios';
import { httpClient } from '@/shared/api/httpClient';
import type { Profile } from '../sessionSlice';
import type { Credentials } from '../validation/login';

const options = { headers: { 'X-DealWise': '1' } };
export const protectedApi = axios.create({
  baseURL: httpClient.defaults.baseURL ?? '/',
  timeout: httpClient.defaults.timeout ?? 10000,
});
let access: string | undefined;
let renewal: Promise<void> | undefined;

async function issue(path: 'login' | 'refresh', data?: Credentials) {
  const response = await httpClient.post<{ accessToken: string }>('auth/' + path, data, options);
  access = response.data.accessToken;
}

async function refresh() {
  if (!renewal) {
    renewal = rotate().finally(() => {
      renewal = undefined;
    });
  }
  return renewal;
}

async function rotate() {
  const run = () => issue('refresh');
  if (navigator.locks) await navigator.locks.request('dealwise-session', run);
  else await run();
}

protectedApi.interceptors.request.use((config) => {
  config.headers.set('Authorization', 'Bearer ' + access);
  return config;
});

protectedApi.interceptors.response.use(undefined, async (error: unknown) => {
  if (!isAxiosError(error) || error.response?.status !== 401 || !error.config) throw error;
  const config = error.config;
  if (config.headers.has('X-Session-Retry')) {
    access = undefined;
    throw error;
  }
  config.headers.set('X-Session-Retry', '1');
  if (config.headers.get('Authorization') === 'Bearer ' + access) {
    access = undefined;
    await refresh();
  }
  return protectedApi.request(config);
});

export async function profile() {
  if (!access) await refresh();
  return (await protectedApi.get<Profile>('auth/me')).data;
}

export async function login(credentials: Credentials) {
  await issue('login', credentials);
  return profile();
}

export function forget() {
  access = undefined;
}

export async function logout() {
  if (renewal) await renewal.catch(forget);
  await httpClient.post('auth/logout', null, options);
  forget();
}
