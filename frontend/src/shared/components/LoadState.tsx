import { Button } from '@/shared/components/ui/button';

type Props = { name: string; loading: boolean; failed: boolean; retry: () => unknown };

export function LoadState({ name, loading, failed, retry }: Props) {
  if (loading) return <p role="status">Loading {name}…</p>;
  if (!failed) return null;
  return (
    <div role="alert" className="profile-body">
      Couldn’t load your {name}.{' '}
      <Button variant="outline" onClick={() => void retry()}>
        Retry
      </Button>
    </div>
  );
}
