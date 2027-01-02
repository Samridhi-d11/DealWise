import { Button } from '@/shared/components/ui/button';

type Props = { message: string; retry: () => unknown; action?: string; className?: string };

export function RetryNotice({ message, retry, action = 'Retry', className = 'mt-3' }: Props) {
  return (
    <div role="alert" className={className}>
      {message}{' '}
      <Button variant="outline" onClick={() => void retry()}>
        {action}
      </Button>
    </div>
  );
}
