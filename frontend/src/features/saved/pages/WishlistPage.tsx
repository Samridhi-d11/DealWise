import { Trash2 } from 'lucide-react';
import { Link } from 'react-router-dom';
import { MemberHeader } from '@/shared/components/account/MemberHeader';
import { Button } from '@/shared/components/ui/button';
import { formatMoment } from '@/shared/utils/dates';
import { formatMoney } from '@/shared/utils/money';
import { searchLink } from '@/shared/utils/searchLink';
import { useSetWishlistMutation, useWishlistQuery, type WishlistEntry } from '../api/savedApi';
import { LoadState } from '../components/LoadState';

export default function WishlistPage() {
  const { data, isLoading, isError, refetch } = useWishlistQuery(undefined, {
    refetchOnMountOrArgChange: true,
  });
  return (
    <div className="dw-profile dw-cards">
      <title>Wishlist · DealWise</title>
      <MemberHeader />
      <main>
        <h1 tabIndex={-1}>Wishlist</h1>
        <p className="text-muted-foreground">Open a product to compare its price again.</p>
        <LoadState name="wishlist" loading={isLoading} failed={isError} retry={refetch} />
        {data && !isError && <Entries entries={data} />}
      </main>
    </div>
  );
}

function Entries({ entries }: { entries: WishlistEntry[] }) {
  if (!entries.length)
    return (
      <p className="profile-body">
        Nothing saved yet. <Link to="/search">Search for a product</Link> and save it here.
      </p>
    );
  return (
    <ul className="dw-rows">
      {entries.map((entry) => (
        <Entry key={entry.variantId} entry={entry} />
      ))}
    </ul>
  );
}

function Entry({ entry }: { entry: WishlistEntry }) {
  const [change, { isLoading, isError }] = useSetWishlistMutation();
  return (
    <li className="dw-row">
      <div className="min-w-0 flex-1">
        <Link to={searchLink(entry.product, entry.variant)}>{entry.product}</Link>
        {entry.variant && <p>{entry.variant}</p>}
        {entry.total !== null && entry.observedAt ? (
          <p className="text-sm">
            {formatMoney(entry.total)} at {entry.merchant}, seen {formatMoment(entry.observedAt)}
          </p>
        ) : (
          <p className="text-sm">No price from the last 24 hours</p>
        )}
        {isError && <p role="alert">Couldn’t remove this. Please try again.</p>}
      </div>
      <Button
        variant="outline"
        disabled={isLoading}
        aria-label={`Remove ${entry.product} ${entry.variant}`.trim()}
        onClick={() => void change({ variant: entry.variantId, saved: false })}
      >
        <Trash2 size={15} />
      </Button>
    </li>
  );
}
