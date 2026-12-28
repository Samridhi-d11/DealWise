import { Activity, CircleCheck, CircleX, LoaderCircle, RefreshCw } from 'lucide-react';
import { Button } from '@/shared/components/ui/button';
import { cn } from '@/shared/utils/cn';
import { ConnectionDiagram, type ConnectionState } from './ConnectionDiagram';
import { useHealthQuery } from './healthApi';

const messages = {
  connected: {
    title: 'API connected',
    action: 'Check again',
    icon: CircleCheck,
    description: 'The React app received a valid response from the DealWise API.',
  },
  checking: {
    title: 'Checking connection',
    action: 'Checking…',
    icon: LoaderCircle,
    description: 'Waiting for a response from the local API.',
  },
  failed: {
    title: 'Connection failed',
    action: 'Retry connection',
    icon: CircleX,
    description: 'Check that the .NET API is running and the proxy points to the correct port.',
  },
};

function useConnection() {
  const { data, isFetching, isError, refetch, error } = useHealthQuery();
  let state: ConnectionState = 'checking';
  if (!isFetching && isError) state = 'failed';
  if (!isFetching && !isError && data) state = 'connected';
  const current = state === 'connected' ? data : undefined;
  const reason = error && 'status' in error ? String(error.status) : '';
  return { state, current, reason, refetch, lastSuccess: data?.checkedAt };
}

export default function ConnectionPage() {
  const { state, current, reason, refetch, lastSuccess } = useConnection();
  const { title, action, description, icon: Icon } = messages[state];
  const isFetching = state === 'checking';
  const isError = state === 'failed';
  return (
    <>
      <h1 className="mb-7 text-4xl font-semibold tracking-[-0.045em] sm:text-5xl">
        Connection overview
      </h1>
      <section
        className={cn(
          'grid overflow-hidden rounded-3xl border border-border bg-card shadow-sm',
          'md:grid-cols-[1.12fr_1fr]',
        )}
      >
        <div className="p-7 sm:p-10">
          <div role="status" aria-live="polite">
            <Icon size={32} className={isError ? 'text-red-700' : 'text-primary'} />
            <h2 className="mt-4 text-2xl font-semibold tracking-tight">{title}</h2>
            <p className="mt-2 max-w-sm text-base leading-relaxed text-muted-foreground">
              {description}
            </p>
            {isError && reason && <p className="mt-1 font-mono text-sm text-red-700">{reason}</p>}
          </div>
          <Button className="mt-6" disabled={isFetching} onClick={() => void refetch()}>
            <RefreshCw size={16} className={isFetching ? 'motion-safe:animate-spin' : ''} />
            {action}
          </Button>
        </div>
        <ConnectionDiagram state={state} />
      </section>
      <section className="mt-9" aria-labelledby="details">
        <h2 id="details" className="mb-4 flex items-center gap-2 text-lg font-semibold">
          <Activity size={19} />
          Request details
        </h2>
        <dl
          className={cn(
            'grid grid-cols-2 gap-6 rounded-2xl border border-border bg-card p-6',
            'lg:grid-cols-[1.5fr_1fr_1fr_1fr]',
          )}
        >
          <Metric label="Endpoint" value="GET /api/v1/health" wide />
          <Metric
            label="Response"
            value={current ? JSON.stringify({ status: current.status }) : '—'}
            wide
          />
          <Metric label="Round trip" value={current ? current.elapsedMs + ' ms' : '—'} />
          <Metric
            label="Last success"
            value={lastSuccess ? new Date(lastSuccess).toLocaleTimeString() : '—'}
          />
        </dl>
        <p className="mt-4 text-sm text-muted-foreground">
          This check covers the local API only. MySQL and shopping providers are outside its scope.
        </p>
      </section>
    </>
  );
}

function Metric({ label, value, wide = false }: { label: string; value: string; wide?: boolean }) {
  return (
    <div className={wide ? 'col-span-2 sm:col-span-1' : ''}>
      <dt className="text-sm text-muted-foreground">{label}</dt>
      <dd className="mt-2 font-mono text-sm font-medium">{value}</dd>
    </div>
  );
}
