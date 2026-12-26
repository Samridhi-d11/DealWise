import { BadgeCheck, Pencil, Trash2 } from 'lucide-react';
import { EmptyState } from '@/shared/components/EmptyState';
import { Button } from '@/shared/components/ui/button';
import { formatDay } from '@/shared/utils/dates';
import { keyOf, type Membership } from '../api/membershipsApi';
export type Panel = { mode: 'add' } | { mode: 'edit' | 'remove'; item: Membership };
type Props = { items: Membership[]; busy: boolean; open: (value: Panel) => void };
function period(item: Membership) {
  if (!item.expiresOn) return 'No expiry date set';
  return (item.active ? 'Active through ' : 'Ended ') + formatDay(item.expiresOn);
}
function status(item: Membership) {
  if (!item.available) return 'Unavailable';
  return item.active ? 'Active' : 'Expired';
}
export function MembershipList({ items, busy, open }: Props) {
  const saved = items.filter((item) => item.saved);
  if (!items.length && busy) return null;
  if (!items.length) return <p role="status">The membership catalog is unavailable.</p>;
  if (!saved.length)
    return (
      <EmptyState
        icon={BadgeCheck}
        title="No saved memberships yet"
        hint="Choose a store and plan to add your first membership."
      />
    );
  return (
    <div className="dw-card-grid dw-shelf">
      {saved.map((item) => (
        <article className="dw-card-item dw-pass" data-active={item.active} key={keyOf(item)}>
          <div className="profile-row">
            <span>{item.merchant}</span>
            <small className="dw-badge">{status(item)}</small>
          </div>
          <h2>{item.plan}</h2>
          <p>{item.available ? period(item) : 'This plan is no longer offered.'}</p>
          <footer>
            {item.available && (
              <Button
                disabled={busy}
                variant="outline"
                onClick={() => open({ mode: 'edit', item })}
              >
                <Pencil size={15} />
                {item.active ? 'Edit' : 'Renew'}
              </Button>
            )}
            <Button
              disabled={busy}
              variant="outline"
              onClick={() => open({ mode: 'remove', item })}
            >
              <Trash2 size={15} />
              Remove
            </Button>
          </footer>
        </article>
      ))}
    </div>
  );
}
