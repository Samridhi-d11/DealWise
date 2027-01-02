import { RetryNotice } from './RetryNotice';

type Props = { name: string; loading: boolean; failed: boolean; retry: () => unknown };

export function LoadState({ name, loading, failed, retry }: Props) {
  if (loading) return <p role="status">Loading {name}…</p>;
  if (!failed) return null;
  return (
    <RetryNotice message={`Couldn’t load your ${name}.`} retry={retry} className="profile-body" />
  );
}
