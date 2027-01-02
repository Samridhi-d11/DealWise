import axios from 'axios';

export const REQUEST_TIMEOUT_MS = 10_000;

export const httpClient = axios.create({
  baseURL: '/api/v1/',
  timeout: REQUEST_TIMEOUT_MS,
  headers: { Accept: 'application/json' },
});
