import type { ReactNode } from 'react';
import { ArrowRight } from 'lucide-react';
import { Link } from 'react-router-dom';

type Props = {
  id: string;
  title: string;
  to: string;
  action: string;
  state: { isLoading: boolean; isError: boolean };
  children: ReactNode;
};

// One unavailable tile never blocks the rest of the home page.
export function Tile({ id, title, to, action, state, children }: Props) {
  return (
    <div role="region" aria-labelledby={id} className="dw-tile">
      <div className="profile-row">
        <h2 id={id}>{title}</h2>
        <Link to={to}>
          {action} <ArrowRight size={16} aria-hidden="true" />
        </Link>
      </div>
      {state.isLoading && <p>Loading…</p>}
      {state.isError && <p>Not available right now.</p>}
      {children}
    </div>
  );
}
