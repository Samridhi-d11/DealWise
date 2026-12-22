import { useState } from 'react';
import { Trash2 } from 'lucide-react';
import { Link } from 'react-router-dom';
import { MemberHeader } from '@/shared/components/account/MemberHeader';
import { Button } from '@/shared/components/ui/button';
import { Dialog } from '@/shared/components/ui/Dialog';
import { formatMoment } from '@/shared/utils/dates';
import { useHistoryQuery, useRemoveHistoryMutation, type HistoryEntry } from '../api/savedApi';
import { LoadState } from '../components/LoadState';

export default function HistoryPage() {
  const { data, isLoading, isError, refetch } = useHistoryQuery(undefined, {
    refetchOnMountOrArgChange: true,
  });
  const [clearing, setClearing] = useState(false);
  return (
    <div className="dw-profile dw-cards">
      <title>Search history · DealWise</title>
      <MemberHeader />
      <main>
        <div className="profile-row">
          <h1 tabIndex={-1}>Search history</h1>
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
  if (!entries.length) return <p className="profile-body">No searches yet.</p>;
  return (
    <>
      {isError && <p role="alert">Couldn’t remove that search. Please try again.</p>}
      <ul className="dw-rows">
        {entries.map((entry) => (
          <li key={entry.id} className="dw-row">
            <div className="min-w-0 flex-1 wrap-anywhere">
              <Link to={`/search?q=${encodeURIComponent(entry.query)}`}>{entry.query}</Link>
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
    <Dialog title="Clear search history?" close={close} busy={isLoading}>
      <div className="modal-body">
        This removes every saved search. Your lists and wishlist stay as they are.
        {isError && <p role="alert">Couldn’t clear your history. Please try again.</p>}
      </div>
      <div className="modal-actions">
        <Button variant="outline" onClick={close} disabled={isLoading}>
          Cancel
        </Button>
        <Button className="danger" onClick={() => void confirm()} disabled={isLoading}>
          Clear all searches
        </Button>
      </div>
    </Dialog>
  );
}
