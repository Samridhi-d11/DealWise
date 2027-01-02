import session, {
  signedOut,
  sessionExpired,
  passwordUpdated,
} from '@/features/authentication/sessionSlice';
import { configureStore, createListenerMiddleware, isAnyOf } from '@reduxjs/toolkit';
import { baseApi } from '@/shared/api/baseApi';
import type { SessionAccess } from '@/shared/api/sessionAccess';

// Loaded on first use, so public pages do not download the session code.
const sessionAccess: SessionAccess = {
  loadClient: async () => (await import('@/features/authentication/api/session')).protectedApi,
  expired: sessionExpired,
};

export function createAppStore() {
  const cleanup = createListenerMiddleware();
  cleanup.startListening({
    matcher: isAnyOf(signedOut, sessionExpired, passwordUpdated),
    effect: (_, api) => {
      api.dispatch(baseApi.util.resetApiState());
    },
  });
  return configureStore({
    devTools: false,
    reducer: { session, [baseApi.reducerPath]: baseApi.reducer },
    middleware: (defaults) =>
      defaults({ thunk: { extraArgument: sessionAccess } })
        .prepend(cleanup.middleware)
        .concat(baseApi.middleware),
  });
}

export const store = createAppStore();

export type RootState = ReturnType<typeof store.getState>;
