import { Link } from 'react-router-dom';
import { RetryNotice } from '@/shared/components/RetryNotice';
import { useSavingsQuery, type StoreSaving } from '../api/savingsApi';
import { StoreSavingCard } from './StoreSavingCard';

export function SavingsPanel({ variant }: { variant: string }) {
  const { data, isFetching, isError, refetch } = useSavingsQuery(variant);
  return (
    <div role="region" aria-labelledby="savings" className="mt-8">
      <h3 id="savings" className="text-lg font-semibold">
        Your best way to pay
      </h3>
      <p className="text-sm text-muted-foreground">
        Uses your <Link to="/cards">saved cards</Link>, <Link to="/memberships">memberships</Link>{' '}
        and offers with checked terms.
      </p>
      {isFetching && <p role="status">Working out your savings…</p>}
      {!isFetching && isError && (
        <RetryNotice
          message="Couldn’t work out your savings."
          action="Retry savings"
          retry={refetch}
        />
      )}
      {!isFetching && data && <Stores stores={data} />}
    </div>
  );
}

function Stores({ stores }: { stores: StoreSaving[] }) {
  // One known total has nothing to be lower than, so it is not called the lowest.
  const canRank = stores.filter((store) => store.delivery !== null).length > 1;
  return (
    <>
      <ol className="dw-card-grid">
        {stores.map((store, index) => (
          <StoreSavingCard key={store.url} store={store} best={index === 0 && canRank} />
        ))}
      </ol>
      <p className="mt-4 text-sm text-muted-foreground">
        {stores.length ? (
          <>
            Card rewards are estimates. They assume your full reward limit is still available and
            that the product isn’t excluded by your bank.
          </>
        ) : (
          'No store has a recent price, so there’s nothing to work out yet.'
        )}
      </p>
    </>
  );
}
