import { Suspense, type ReactNode } from 'react';
import { ShoppingBag } from 'lucide-react';
import { Link, NavLink, useLocation } from 'react-router-dom';
import { firstInitial } from '@/shared/utils/firstInitial';
import { groups } from './links';
import { PageFocus, SkipLink } from './SkipLink';
import './shell.css';

type Props = { name: string; children: ReactNode; end: ReactNode };

export function AppShell({ name, children, end }: Props) {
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
                      {to === '/profile' ? (
                        <b className="dw-avatar" aria-hidden="true">
                          {firstInitial(name)}
                        </b>
                      ) : (
                        <Icon size={20} aria-hidden="true" />
                      )}
                      {label}
                    </NavLink>
                  </li>
                ))}
              </ul>
            </div>
          ))}
        </nav>
        <div className="dw-shell-end">{end}</div>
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
