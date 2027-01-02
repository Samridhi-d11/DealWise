import { useEffect, useState } from 'react';
import { isAxiosError } from 'axios';
import { useDispatch } from 'react-redux';
import { forget, profile, SESSION_CHANNEL } from './api/session';
import { signedIn, signedOut } from './sessionSlice';

// Signs the shopper in again when the page opens, and out when another tab logs out.
export function useRestoreSession() {
  const dispatch = useDispatch();
  const [state, setState] = useState<'checking' | 'ready' | 'guest' | 'failed'>('checking');
  useEffect(() => {
    let current = true;
    const channel = new BroadcastChannel(SESSION_CHANNEL);
    channel.onmessage = () => {
      current = false;
      forget();
      dispatch(signedOut());
      setState('ready');
    };
    void profile()
      .then((user) => {
        if (!current) return;
        dispatch(signedIn(user));
        setState('ready');
      })
      .catch((error: unknown) => {
        if (!current) return;
        dispatch(signedOut());
        setState(isAxiosError(error) && error.response?.status === 401 ? 'guest' : 'failed');
      });
    return () => {
      current = false;
      channel.close();
    };
  }, [dispatch]);
  return state;
}
