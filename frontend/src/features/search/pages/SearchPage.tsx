import { useSearchParams } from 'react-router-dom';
import { RecentSearches } from '@/features/saved/components/RecentSearches';
import { Button } from '@/shared/components/ui/button';
import { formatMoment } from '@/shared/utils/dates';
import { isSearchable } from '@/shared/validation/text';
import { searchFailure, useSearchQuery } from '../api/searchApi';
import { Comparison } from '../components/Comparison';
import { SearchBox } from '../components/SearchBox';

export default function SearchPage() {
  const [params, setParams] = useSearchParams();
  const query = params.get('q')?.trim() ?? '';
  const saved = params.get('saved') === '1';
  const search = (text: string) => setParams({ q: text });
  return (
    <div className="dw-profile dw-cards">
      <title>Compare · DealWise</title>
      <main>
        <h1 tabIndex={-1}>Compare</h1>
        <p className="text-muted-foreground">
          Search for one exact product to compare its full price across stores.
        </p>
        <SearchBox key={query} initial={query} search={search} />
        {!query && <RecentSearches />}
        {isSearchable(query) && <Results query={query} saved={saved} search={search} />}
      </main>
    </div>
  );
}

type Props = { query: string; saved: boolean; search: (text: string) => void };

function Results({ query, saved, search }: Props) {
  const { currentData, isFetching, error, refetch } = useSearchQuery({ q: query, saved });
  if (isFetching) return <p role="status">Checking stores…</p>;
  if (error || !currentData)
    return (
      <div role="alert" className="profile-body">
        <p>{searchFailure(error)}</p>
        <Button className="mt-4" variant="outline" onClick={() => void refetch()}>
          Retry
        </Button>
      </div>
    );
  return (
    <>
      {currentData.isSample && (
        <p className="dw-notice">
          <strong>Sample data.</strong> These products and prices are invented for testing.
        </p>
      )}
      {currentData.isOutdated && (
        <div className="dw-notice" role="status">
          <p>
            <strong>Couldn’t refresh prices.</strong> We couldn’t check stores right now, so these
            are the results from {formatMoment(currentData.observedAt)}.
          </p>
          <Button className="mt-3" variant="outline" onClick={() => void refetch()}>
            Try again
          </Button>
        </div>
      )}
      <Comparison result={currentData} search={search} />
    </>
  );
}
