import { ArrowUpRight, ShoppingBag, Terminal } from 'lucide-react';
import { Outlet } from 'react-router-dom';
import { Button } from '@/shared/components/ui/button';

export function SystemLayout() {
  return (
    <>
      <header className="border-b border-border bg-card">
        <div className="mx-auto flex max-w-6xl items-center justify-between gap-2 px-5 py-4 sm:px-10">
          <div className="flex items-center gap-2.5 text-xl font-bold tracking-tight sm:text-2xl">
            <span className="grid size-10 place-items-center rounded-xl bg-primary text-lime-200">
              <ShoppingBag size={23} strokeWidth={2.3} />
            </span>
            DealWise
          </div>
          <Button variant="outline" asChild className="px-3 py-2">
            <a href="/swagger/index.html" target="_blank" rel="noreferrer">
              Swagger UI <ArrowUpRight size={16} />
            </a>
          </Button>
        </div>
      </header>
      <main className="mx-auto max-w-5xl px-5 pt-11 pb-12 sm:px-10 sm:pt-16">
        <div className="mb-4 flex items-center gap-2 text-xs font-bold tracking-[.16em] text-primary uppercase">
          <Terminal size={16} /> Local development
        </div>
        <Outlet />
      </main>
    </>
  );
}
