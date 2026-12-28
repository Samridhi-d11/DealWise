import axios, { isAxiosError, type InternalAxiosRequestConfig } from 'axios';
import { httpClient, REQUEST_TIMEOUT_MS } from '@/shared/api/httpClient';
import type { Profile } from '../sessionSlice';
import type { Credentials } from '../validation/login';

// The server requires this header, which another site cannot add without permission.
export const sessionRequest = { headers: { 'X-DealWise': '1' } };
export const protectedApi = axios.create({
  baseURL: httpClient.defaults.baseURL ?? '/',
  timeout: REQUEST_TIMEOUT_MS,
});
// Session binding only. The server authenticates and validates the JWT.
function sessionId(bearer: unknown): unknown {
  if (typeof bearer !== 'string') return;
  const part = bearer.split('.')[1];
  if (!part) return;
  try {
    const claims: unknown = JSON.parse(atob(part.replaceAll('-', '+').replaceAll('_', '/')));
    if (claims && typeof claims === 'object' && 'sid' in claims) return claims.sid;
    return;
  } catch {
    // An unreadable token has no session id, and matchesSession then refuses to repeat a write.
    return;
  }
}
// Tells the other tabs that this browser logged out.
export const SESSION_CHANNEL = 'dealwise-auth';

let generation = 0;
let access: string | undefined;
let renewal: Promise<void> | undefined;

async function issue(path: 'login' | 'refresh', credentials?: Credentials) {
  const started = generation;
  const response = await httpClient.post<{ accessToken: string }>(
    'auth/' + path,
    credentials,
    sessionRequest,
  );
  if (started !== generation) throw new axios.CanceledError();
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

function authorize(config: InternalAxiosRequestConfig) {
  config.headers.set('Authorization', 'Bearer ' + access);
  return config;
}

// A request that starts during a renewal waits for the new token.
protectedApi.interceptors.request.use((config) =>
  renewal ? renewal.then(() => authorize(config)) : authorize(config),
);

function matchesSession(original: unknown, method?: string) {
  if (!access) return false;
  if (method !== 'get' && !original) return false;
  return original === sessionId(access);
}
protectedApi.interceptors.response.use(undefined, async (error: unknown) => {
  if (!isAxiosError(error) || error.response?.status !== 401 || !error.config) throw error;
  const config = error.config;
  if (config.headers.has('X-Session-Retry')) {
    access = undefined;
    throw error;
  }
  config.headers.set('X-Session-Retry', '1');
  const isCurrent = config.headers.get('Authorization') === 'Bearer ' + access;
  if (isCurrent) access = undefined;
  // Requests refused together share one renewal. Without the wait, the later ones sign out.
  if (isCurrent || renewal) await refresh();
  const original = sessionId(config.headers.get('Authorization'));
  if (!matchesSession(original, config.method)) {
    forget();
    throw error;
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
  generation++;
  access = undefined;
}

export async function logout() {
  if (renewal) await renewal.catch(forget);
  await httpClient.post('auth/logout', null, sessionRequest);
  forget();
}
