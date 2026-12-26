import { Button } from '@/shared/components/ui/button';
import { formatMoment } from '@/shared/utils/dates';
import { insightsFailure, useLazyInsightsQuery, type Insights } from '../api/insightsApi';
import { StoreInsightCard } from './StoreInsightCard';

// Runs only on request, because reading store pages uses paid provider credits.
export function InsightsPanel({ variant }: { variant: string }) {
  const [check, { data, isFetching, error }] = useLazyInsightsQuery();
  return (
    <div role="region" aria-labelledby="insights" className="mt-8">
      <h3 id="insights" className="text-lg font-semibold">
        Reviews and store offers
      </h3>
      <p className="text-sm text-muted-foreground">
        See what buyers say and which offers each store page shows today.
      </p>
      {isFetching && <p role="status">Reading store pages…</p>}
      {!isFetching && error && (
        <p role="alert" className="mt-3">
          {insightsFailure(error)}
        </p>
      )}
      {!isFetching && data && !error ? (
        <Results insights={data} />
      ) : (
        <Button
          className="mt-3"
          variant="outline"
          disabled={isFetching}
          onClick={() => void check(variant)}
        >
          Check reviews and offers
        </Button>
      )}
    </div>
  );
}

function Results({ insights }: { insights: Insights }) {
  const { stores } = insights;
  if (!stores.length) return <p role="status">No store page to read for this product yet.</p>;
  const unread = stores.filter((store) => !store.wasRead).map((store) => store.merchant);
  return (
    <>
      <p role="status" className="mt-3 text-sm text-muted-foreground">
        {insights.isSample ? (
          'Sample data. These reviews and offers are invented for testing.'
        ) : (
          <>
            Read {formatMoment(insights.checkedAt)}. A store may group reviews of several colours or
            sizes.
          </>
        )}
      </p>
      {stores.some((store) => store.offers.length > 0) && (
        <p className="dw-notice">
          DealWise hasn’t checked the terms of these offers, so your savings above don’t include
          them. Confirm the price at the store before you pay.
        </p>
      )}
      <ul className="dw-card-grid">
        {stores
          .filter((store) => store.wasRead)
          .map((store) => (
            <StoreInsightCard key={store.url} store={store} />
          ))}
      </ul>
      {unread.length > 0 && (
        <p className="mt-4 text-sm text-muted-foreground">Couldn’t read: {unread.join(', ')}.</p>
      )}
    </>
  );
}
