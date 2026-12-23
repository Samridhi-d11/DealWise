import session, {
  signedOut,
  sessionExpired,
  passwordUpdated,
} from '@/features/authentication/sessionSlice';
import { configureStore, createListenerMiddleware, isAnyOf } from '@reduxjs/toolkit';
import { baseApi } from '@/shared/api/baseApi';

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
    middleware: (defaults) => defaults().prepend(cleanup.middleware).concat(baseApi.middleware),
  });
}

export const store = createAppStore();

export type RootState = ReturnType<typeof store.getState>;
