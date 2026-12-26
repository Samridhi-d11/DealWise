import { useState } from 'react';
import { ListChecks, ListPlus, Plus } from 'lucide-react';
import { Link, useSearchParams } from 'react-router-dom';
import { EmptyState } from '@/shared/components/EmptyState';
import { LoadState } from '@/shared/components/LoadState';
import { Button } from '@/shared/components/ui/button';
import { formatMoney } from '@/shared/utils/money';
import { useListsQuery, type ListSummary } from '../api/listsApi';
import { ListDrawer } from '../components/ListDrawer';
import { ListView } from '../components/ListView';

export default function ListsPage() {
  const id = useSearchParams()[0].get('list');
  return (
    <div className="dw-profile dw-cards">
      <title>Lists · DealWise</title>
      <main>
        {id ? (
          <>
            <p className="mb-3">
              <Link to="/lists">All lists</Link>
            </p>
            <ListView key={id} id={id} />
          </>
        ) : (
          <Overview />
        )}
      </main>
    </div>
  );
}

function Overview() {
  const { data, isLoading, isError, refetch } = useListsQuery(undefined, {
    refetchOnMountOrArgChange: true,
  });
  const [adding, setAdding] = useState(false);
  const [message, notify] = useState('');
  return (
    <>
      <div className="profile-row">
        <h1 tabIndex={-1}>Lists</h1>
        <Button onClick={() => setAdding(true)}>
          <Plus size={17} /> Add list
        </Button>
      </div>
      <p className="text-muted-foreground">
        Set a budget and see which stores and cards make the whole list cheapest.
      </p>
      {message && (
        <p role="status" className="profile-saved">
          {message}
        </p>
      )}
      <LoadState name="lists" loading={isLoading} failed={isError} retry={refetch} />
      {data && !isError && <Lists lists={data} />}
      {adding && (
        <ListDrawer
          close={() => setAdding(false)}
          done={(text) => {
            notify(text);
            setAdding(false);
          }}
        />
      )}
    </>
  );
}

function Lists({ lists }: { lists: ListSummary[] }) {
  if (!lists.length)
    return (
      <EmptyState
        icon={ListPlus}
        title="No lists yet"
        hint="Create a list, then add products from the search page."
      />
    );
  return (
    <ul className="dw-card-grid dw-shelf">
      {lists.map((list) => (
        <li key={list.id} className="dw-card-item dw-list-card dw-tap">
          <ListChecks size={26} aria-hidden="true" />
          <h2 className="wrap-anywhere">
            <Link className="dw-cover" to={`/lists?list=${list.id}`}>
              {list.name}
            </Link>
          </h2>
          <p>
            {list.items} {list.items === 1 ? 'product' : 'products'}
          </p>
          <p className="dw-list-budget">
            {list.budget === null ? 'No budget set' : `Budget ${formatMoney(list.budget)}`}
          </p>
        </li>
      ))}
    </ul>
  );
}
