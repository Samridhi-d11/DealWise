import { Link } from 'react-router-dom';
import { Button } from '@/shared/components/ui/button';
import { useSavingsQuery } from '../api/savingsApi';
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
        <div role="alert" className="mt-3">
          Couldn’t work out your savings.{' '}
          <Button variant="outline" onClick={() => void refetch()}>
            Retry savings
          </Button>
        </div>
      )}
      {!isFetching && data && (
        <>
          <ol className="dw-card-grid">
            {data.map((store, index) => (
              <StoreSavingCard
                key={store.url}
                store={store}
                best={index === 0 && data.filter((other) => other.delivery !== null).length > 1}
              />
            ))}
          </ol>
          <p className="mt-4 text-sm text-muted-foreground">
            {data.length
              ? 'Card rewards are estimates. They assume your full reward limit is still available and that the product isn’t excluded by your bank.'
              : 'No store has a recent price, so there’s nothing to work out yet.'}
          </p>
        </>
      )}
    </div>
  );
}
