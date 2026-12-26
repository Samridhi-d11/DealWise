import { useState } from 'react';
import { Button } from '@/shared/components/ui/button';
import { Dialog } from '@/shared/components/ui/Dialog';
import { useDeleteAddressMutation } from '../api/addressesApi';
import { feedback } from '../api/feedback';
import { title, type Address } from '../types/address';
type Props = {
  address: Address;
  items: Address[];
  close: () => void;
  done: (message: string) => void;
};

function actionLabel(busy: boolean, primary: boolean) {
  if (busy) return 'Deleting…';
  return primary ? 'Delete and set default' : 'Delete address';
}

export function DeleteAddressDialog({ address, items, close, done }: Props) {
  const [next, select] = useState('');
  const [remove, { error, isLoading }] = useDeleteAddressMutation();
  const primary = address.isDefault;
  async function confirm() {
    const id = address.publicId;
    const result = await remove(primary ? { id, replacementId: next } : { id });
    if (!result.error) done('Address deleted.');
  }
  return (
    <Dialog
      title={primary ? 'Delete default address?' : 'Delete address?'}
      close={close}
      busy={isLoading}
    >
      <div className="modal-body">
        <p>
          Remove <strong>{title(address)}</strong> in {address.city} – {address.postalCode}? This
          can’t be undone.
        </p>
        {primary && (
          <fieldset className="mt-4" disabled={isLoading}>
            <legend className="font-semibold">Choose a new default address</legend>
            {items
              .filter((item) => item.publicId !== address.publicId)
              .map((item) => (
                <label className="replacement" key={item.publicId}>
                  <input
                    type="radio"
                    name="replacement"
                    checked={item.publicId === next}
                    onChange={() => select(item.publicId)}
                  />
                  <span>
                    <strong>{title(item)}</strong>
                    <br />
                    {item.addressLine1}, {item.city} – {item.postalCode}
                  </span>
                </label>
              ))}
          </fieldset>
        )}
        {error && (
          <p role="alert" className="dw-error">
            {feedback(error)}
          </p>
        )}
      </div>
      <div className="modal-actions">
        <Button variant="outline" onClick={close} disabled={isLoading}>
          Cancel
        </Button>
        <Button
          className="danger"
          disabled={isLoading || (primary && !next)}
          onClick={() => {
            void confirm();
          }}
        >
          {actionLabel(isLoading, primary)}
        </Button>
      </div>
    </Dialog>
  );
}
