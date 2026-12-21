import { useState } from 'react';
import { LogOut } from 'lucide-react';
import { Button } from '@/shared/components/ui/button';
import { logout } from '../api/session';
import { useEndSession } from '../useEndSession';

export function LogoutButton({ disabled = false }: { disabled?: boolean }) {
  const [status, setStatus] = useState<'ready' | 'pending' | 'failed'>('ready');
  const endSession = useEndSession();
  async function leave() {
    setStatus('pending');
    try {
      await logout();
      endSession();
    } catch {
      setStatus('failed');
    }
  }
  return (
    <div>
      {status === 'failed' && (
        <p role="alert" className="dw-error">
          Could not log out. Please try again.
        </p>
      )}
      <Button
        variant="outline"
        disabled={disabled || status === 'pending'}
        onClick={() => void leave()}
      >
        <LogOut size={17} />
        Log out
      </Button>
    </div>
  );
}
