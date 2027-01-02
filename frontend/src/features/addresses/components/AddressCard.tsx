import { BriefcaseBusiness, CheckCircle2, House, MapPin, Pencil, Trash2 } from 'lucide-react';
import { typeIds } from '@/shared/validation/address';
import { title, type Address } from '../types/address';

export type Panel = { mode: 'add' } | { mode: 'edit' | 'delete'; id: string };
type Props = {
  address: Address;
  only: boolean;
  busy: boolean;
  open: (panel: Panel) => void;
  choose: (id: string) => void;
};
const icons = {
  [typeIds.Home]: House,
  [typeIds.Office]: BriefcaseBusiness,
  [typeIds.Other]: MapPin,
};

export function AddressCard({ address, only, busy, open, choose }: Props) {
  const Icon = icons[address.addressType];
  const id = address.publicId;
  return (
    <article className="saved-address">
      <div className="saved-heading">
        <span>
          <Icon size={21} />
        </span>
        <h2>{title(address)}</h2>
        {address.isDefault && (
          <small>
            <CheckCircle2 size={15} />
            Default
          </small>
        )}
      </div>
      <address>
        {[address.addressLine1, address.addressLine2, address.addressLine3, address.addressLine4]
          .filter(Boolean)
          .join(', ')}
        <br />
        {[address.city, address.district !== address.city && address.district, address.state]
          .filter(Boolean)
          .join(', ')}{' '}
        – {address.postalCode}
      </address>
      <div className="saved-actions">
        <button disabled={busy} onClick={() => open({ mode: 'edit', id })}>
          <Pencil size={15} />
          Edit
        </button>
        <button disabled={busy || only} onClick={() => open({ mode: 'delete', id })}>
          <Trash2 size={15} />
          Delete
        </button>
        {!address.isDefault && (
          <button disabled={busy} onClick={() => choose(id)}>
            Set as default
          </button>
        )}
      </div>
      {only && (
        <p className="text-sm text-muted-foreground">
          Add another address before deleting this one.
        </p>
      )}
    </article>
  );
}
