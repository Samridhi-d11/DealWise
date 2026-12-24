import { useDispatch } from 'react-redux';
import { signedOut, passwordUpdated } from './sessionSlice';
import { forget } from './api/session';

export function useEndSession() {
  const dispatch = useDispatch();
  return (passwordChanged = false) => {
    forget();
    dispatch(passwordChanged ? passwordUpdated() : signedOut());
    const channel = new BroadcastChannel('dealwise-auth');
    channel.postMessage('logout');
    channel.close();
  };
}
