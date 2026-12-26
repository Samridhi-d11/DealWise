import type { ReactNode } from 'react';
import { Button } from './button';
import { Dialog } from './Dialog';

type Props = {
  title: string;
  action: string;
  busy: boolean;
  problem: string | false | undefined;
  close: () => void;
  confirm: () => Promise<void>;
  children: ReactNode;
};

// Asks before something is removed. A failed attempt keeps the dialog open and says why.
export function ConfirmDialog({ title, action, busy, problem, close, confirm, children }: Props) {
  return (
    <Dialog title={title} close={close} busy={busy}>
      <div className="modal-body">
        {children}
        {problem && <p role="alert">{problem}</p>}
      </div>
      <div className="modal-actions">
        <Button variant="outline" onClick={close} disabled={busy}>
          Cancel
        </Button>
        <Button className="danger" onClick={() => void confirm()} disabled={busy}>
          {action}
        </Button>
      </div>
    </Dialog>
  );
}
