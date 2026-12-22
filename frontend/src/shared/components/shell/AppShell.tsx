import { Suspense, type ReactNode } from 'react';
import { ShoppingBag } from 'lucide-react';
import { Link, NavLink, useLocation } from 'react-router-dom';
import { groups } from './links';
import { PageFocus, SkipLink } from './SkipLink';
import './shell.css';

export function AppShell({ children }: { children: ReactNode }) {
  const { pathname } = useLocation();
  return (
    <div className="dw-shell">
      <header>
        <SkipLink />
        <Link className="dw-brand" to="/home">
          <ShoppingBag size={27} aria-hidden="true" /> DealWise
        </Link>
        <nav aria-label="Main">
          {groups.map((group) => (
            <div key={group.name} role="group" aria-label={group.name}>
              <span aria-hidden="true">{group.name}</span>
              <ul>
                {group.links.map(({ to, label, icon: Icon, tab }) => (
                  <li key={to} data-tab={tab}>
                    <NavLink to={to}>
                      <Icon size={20} aria-hidden="true" />
                      {label}
                    </NavLink>
                  </li>
                ))}
              </ul>
            </div>
          ))}
        </nav>
      </header>
      <Suspense
        fallback={
          <p role="status" className="p-8">
            Loading page…
          </p>
        }
      >
        <div key={pathname} className="dw-content">
          {children}
          <PageFocus />
        </div>
      </Suspense>
    </div>
  );
}
