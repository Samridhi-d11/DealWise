import { baseApi } from '@/shared/api/baseApi';

interface HealthCheck {
  status: 'ok';
  elapsedMs: number;
  checkedAt: number;
}

export const healthApi = baseApi.injectEndpoints({
  endpoints: (build) => ({
    health: build.query<HealthCheck, void>({
      keepUnusedDataFor: 0,
      async queryFn(_arg, _api, _options, request) {
        const start = performance.now();
        const result = await request({ url: 'health' });
        if (result.error) return { error: result.error };
        const body = result.data;
        if (!body || typeof body !== 'object' || !('status' in body) || body.status !== 'ok') {
          return { error: { status: 'INVALID_RESPONSE' } };
        }
        return {
          data: {
            status: 'ok',
            elapsedMs: Math.round(performance.now() - start),
            checkedAt: Date.now(),
          },
        };
      },
    }),
  }),
});

export const { useHealthQuery } = healthApi;
