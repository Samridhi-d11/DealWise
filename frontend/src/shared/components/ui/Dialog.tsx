import * as Modal from '@radix-ui/react-dialog';
import { X } from 'lucide-react';
import { useState, type ReactNode } from 'react';
import { focusHeading } from '@/shared/utils/focusHeading';
import './dialog.css';

export interface DialogProps {
  title: string;
  children: ReactNode;
  close: () => void;
  busy?: boolean;
}
export function Dialog({
  title,
  children,
  close,
  busy,
  drawer = false,
}: DialogProps & { drawer?: boolean }) {
  const [origin] = useState(() => document.activeElement);
  return (
    <Modal.Root
      open
      onOpenChange={(open) => {
        if (!open && !busy) close();
      }}
    >
      <Modal.Portal>
        <Modal.Overlay className="dw-shade" />
        <Modal.Content
          aria-describedby={undefined}
          className={drawer ? 'dw-modal dw-drawer' : 'dw-modal'}
          onEscapeKeyDown={(event) => {
            // An open calendar closes itself first, so Escape does not discard the form.
            if (event.target instanceof Element && event.target.closest('[data-own-escape]'))
              event.preventDefault();
          }}
          onCloseAutoFocus={(event) => {
            event.preventDefault();
            if (origin instanceof HTMLElement && origin.isConnected && !origin.matches(':disabled'))
              origin.focus();
            else focusHeading();
          }}
        >
          <div className="modal-title">
            <Modal.Title>{title}</Modal.Title>
            <Modal.Close aria-label="Close" disabled={busy}>
              <X size={20} />
            </Modal.Close>
          </div>
          {children}
        </Modal.Content>
      </Modal.Portal>
    </Modal.Root>
  );
}
