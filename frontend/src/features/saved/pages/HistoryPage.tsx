import { useState } from 'react';
import { Trash2 } from 'lucide-react';
import { Link } from 'react-router-dom';
import { Button } from '@/shared/components/ui/button';
import { ConfirmDialog } from '@/shared/components/ui/ConfirmDialog';
import { formatMoment } from '@/shared/utils/dates';
import { queryLink } from '@/shared/utils/searchLink';
import { useHistoryQuery, useRemoveHistoryMutation, type HistoryEntry } from '../api/savedApi';
import { LoadState } from '@/shared/components/LoadState';

export default function HistoryPage() {
  const { data, isLoading, isError, refetch } = useHistoryQuery(undefined, {
    refetchOnMountOrArgChange: true,
  });
  const [clearing, setClearing] = useState(false);
  return (
    <div className="dw-profile dw-cards">
      <title>History · DealWise</title>
      <main>
        <div className="profile-row">
          <h1 tabIndex={-1}>History</h1>
          {!!data?.length && (
            <Button variant="outline" onClick={() => setClearing(true)}>
              Clear history
            </Button>
          )}
        </div>
        <p className="text-muted-foreground">
          Your last 50 product searches. Only you can see them. Links are saved as product names.
        </p>
        <LoadState name="history" loading={isLoading} failed={isError} retry={refetch} />
        {data && !isError && <Entries entries={data} />}
        {clearing && <ClearHistory close={() => setClearing(false)} />}
      </main>
    </div>
  );
}

function Entries({ entries }: { entries: HistoryEntry[] }) {
  const [remove, { isLoading, isError }] = useRemoveHistoryMutation();
  if (!entries.length) return <p className="profile-body text-center">No searches yet.</p>;
  return (
    <>
      {isError && <p role="alert">Couldn’t remove that search. Please try again.</p>}
      <ul className="dw-rows">
        {entries.map((entry) => (
          <li key={entry.id} className="dw-row dw-tap">
            <div className="min-w-0 flex-1 wrap-anywhere">
              <Link className="dw-cover" to={queryLink(entry.query)}>
                {entry.query}
              </Link>
              <p className="text-sm">{formatMoment(entry.searchedAt)}</p>
            </div>
            <Button
              variant="outline"
              disabled={isLoading}
              aria-label={`Remove search ${entry.query}`}
              onClick={() => void remove(entry.id)}
            >
              <Trash2 size={15} />
            </Button>
          </li>
        ))}
      </ul>
    </>
  );
}

function ClearHistory({ close }: { close: () => void }) {
  const [remove, { isLoading, isError }] = useRemoveHistoryMutation();
  async function confirm() {
    const result = await remove(undefined);
    if (!result.error) close();
  }
  return (
    <ConfirmDialog
      title="Clear search history?"
      action="Clear all searches"
      busy={isLoading}
      problem={isError && 'Couldn’t clear your history. Please try again.'}
      close={close}
      confirm={confirm}
    >
      This removes every saved search. Your lists and wishlist stay as they are.
    </ConfirmDialog>
  );
}
