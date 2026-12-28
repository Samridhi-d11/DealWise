import { Check, LoaderCircle, Monitor, Server, Unplug } from 'lucide-react';
import { cn } from '@/shared/utils/cn';

export type ConnectionState = 'checking' | 'connected' | 'failed';

export function ConnectionDiagram({ state }: { state: ConnectionState }) {
  const Icon = { checking: LoaderCircle, connected: Check, failed: Unplug }[state];
  return (
    <div
      aria-hidden="true"
      className={cn(
        'diagram flex min-h-48 items-center justify-center md:min-h-72',
        state === 'failed' && 'failure',
      )}
    >
      <div className="flex w-4/5 max-w-72 items-center justify-center pb-5">
        <Node icon={Monitor} label="React" />
        <div className="flex grow items-center">
          <span className="grow border-t-2 border-dashed opacity-50" />
          <div className="grid size-9 place-items-center rounded-full bg-current">
            <Icon
              size={18}
              strokeWidth={3}
              className={cn('text-white', state === 'checking' && 'motion-safe:animate-spin')}
            />
          </div>
          <span className="grow border-t-2 border-dashed opacity-50" />
        </div>
        <Node icon={Server} label=".NET API" />
      </div>
    </div>
  );
}

function Node({ icon: Icon, label }: { icon: typeof Monitor; label: string }) {
  return (
    <div
      className={cn(
        'relative grid size-16 place-items-center rounded-2xl border border-black/5',
        'bg-white shadow-md shadow-black/5 sm:size-20',
      )}
    >
      <Icon size={32} strokeWidth={1.8} />
      <span className="absolute -bottom-8 text-sm font-semibold whitespace-nowrap text-foreground">
        {label}
      </span>
    </div>
  );
}
