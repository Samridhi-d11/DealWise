import { BadgeCheck, Pencil, Trash2 } from 'lucide-react';
import { Button } from '@/shared/components/ui/button';
import { keyOf, type Membership } from '../api/membershipsApi';
export type Panel = { mode: 'add' } | { mode: 'edit' | 'remove'; item: Membership };
type Props = { items: Membership[]; busy: boolean; open: (value: Panel) => void };
const formatter = new Intl.DateTimeFormat('en-IN', { dateStyle: 'medium', timeZone: 'UTC' });
function period(item: Membership) {
  if (!item.expiresOn) return 'No expiry date set';
  return (
    (item.active ? 'Active through ' : 'Ended ') +
    formatter.format(new Date(item.expiresOn + 'T00:00:00Z'))
  );
}
function status(item: Membership) {
  if (!item.available) return 'Unavailable';
  return item.active ? 'Active' : 'Expired';
}
export function MembershipList({ items, busy, open }: Props) {
  const saved = items.filter((p) => p.saved);
  if (!items.length && busy) return null;
  if (!items.length) return <p role="status">The membership catalog is unavailable.</p>;
  if (!saved.length)
    return (
      <section className="profile-body text-center">
        <BadgeCheck className="mx-auto mb-3 text-emerald-700" size={36} />
        <h2>No saved memberships yet</h2>
        <p>Choose a store and plan to add your first membership.</p>
      </section>
    );
  return (
    <div className="dw-card-grid">
      {saved.map((item) => (
        <article className="dw-card-item" key={keyOf(item)}>
          <div className="profile-row">
            <span>{item.merchant}</span>
            <small
              className={
                item.active
                  ? 'rounded-full bg-emerald-100 px-3 py-1'
                  : 'rounded-full bg-amber-100 px-3 py-1 text-amber-900'
              }
            >
              {status(item)}
            </small>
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
