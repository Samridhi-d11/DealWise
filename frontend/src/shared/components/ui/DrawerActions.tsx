import type { ReactNode } from 'react';
import { Button } from './button';

type Props = {
  label: string;
  busy: boolean;
  disabled?: boolean;
  cancel: () => void;
  children?: ReactNode;
};

// The Cancel and Save buttons at the foot of a drawer form.
export function DrawerActions({ label, busy, disabled = false, cancel, children }: Props) {
  return (
    <div className="modal-actions">
      {children}
      <Button type="button" variant="outline" disabled={busy} onClick={cancel}>
        Cancel
      </Button>
      <Button type="submit" disabled={busy || disabled}>
        {busy ? 'Saving…' : label}
      </Button>
    </div>
  );
}
