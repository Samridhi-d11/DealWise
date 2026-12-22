import { BriefcaseBusiness, CheckCircle2, House, MapPin, Pencil, Trash2 } from 'lucide-react';
import { title, type Address } from '../types/address';

export type Panel = { mode: 'add' } | { mode: 'edit' | 'delete'; id: string };
type Props = {
  address: Address;
  only: boolean;
  busy: boolean;
  open: (panel: Panel) => void;
  choose: (id: string) => void;
};
const icons = { 1: House, 2: BriefcaseBusiness, 3: MapPin };
export function AddressCard({ address: a, only, busy, open, choose }: Props) {
  const Icon = icons[a.addressType];
  const id = a.publicId;
  return (
    <article className="saved-address">
      <div className="saved-heading">
        <span>
          <Icon size={21} />
        </span>
        <h2>{title(a)}</h2>
        {a.isDefault && (
          <small>
            <CheckCircle2 size={15} />
            Default
          </small>
        )}
      </div>
      <address>
        {[a.addressLine1, a.addressLine2, a.addressLine3, a.addressLine4]
          .filter(Boolean)
          .join(', ')}
        <br />
        {[a.city, a.district !== a.city && a.district, a.state].filter(Boolean).join(', ')} –{' '}
        {a.postalCode}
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
        {!a.isDefault && (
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
