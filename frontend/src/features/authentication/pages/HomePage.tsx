import { useState } from 'react';
import { useDispatch } from 'react-redux';
import { LogOut } from 'lucide-react';
import { Button } from '@/shared/components/ui/button';
import { AuthLayout } from '@/app/layouts/AuthLayout';
import { logout } from '../api/session';
import { signedOut, type Profile } from '../sessionSlice';

export function HomePage({ user }: { user: Profile }) {
  const dispatch = useDispatch();
  const [status, setStatus] = useState<'ready' | 'pending' | 'failed'>('ready');
  async function leave() {
    setStatus('pending');
    try {
      await logout();
      dispatch(signedOut());
      const channel = new BroadcastChannel('dealwise-auth');
      channel.postMessage('logout');
      channel.close();
    } catch {
      setStatus('failed');
    }
  }
  return (
    <AuthLayout>
      <title>Home · DealWise</title>
      <div className="dw-success wrap-anywhere">
        <h1>Welcome, {user.fullName}</h1>
        <p>You’re logged in as {user.email}.</p>
        {status === 'failed' && (
          <p role="alert" className="dw-error">
            Could not log out. Please try again.
          </p>
        )}
        <Button className="mt-7" disabled={status === 'pending'} onClick={() => void leave()}>
          <LogOut size={17} />
          Log out
        </Button>
      </div>
    </AuthLayout>
  );
}
