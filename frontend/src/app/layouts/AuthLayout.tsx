import type { ReactNode } from 'react';
import { CreditCard, ListChecks, Search, ShoppingBag } from 'lucide-react';
import art from './shopping.svg';
import './auth.css';

const points = [
  { icon: Search, text: 'Compare the full price at each store' },
  { icon: CreditCard, text: 'Count your card and membership rewards' },
  { icon: ListChecks, text: 'Plan a whole list within your budget' },
];

export function AuthLayout({ children, narrow }: { children: ReactNode; narrow?: boolean }) {
  return (
    <main className="dw-signup">
      <aside>
        <div className="dw-brand">
          <ShoppingBag size={31} strokeWidth={2.4} aria-hidden="true" />
          DealWise
        </div>
        <div className="dw-intro">
          <h2>
            Shop smarter.
            <br /> <em>Save more.</em>
          </h2>
          <p>Compare prices, find offers and see what you'll pay, all in one place.</p>
        </div>
        <ul className="dw-points">
          {points.map(({ icon: Icon, text }) => (
            <li key={text}>
              <Icon aria-hidden="true" />
              {text}
            </li>
          ))}
        </ul>
        <img src={art} alt="" />
      </aside>
      <section>
        <div className="dw-panel" data-narrow={narrow}>
          {children}
        </div>
      </section>
    </main>
  );
}
