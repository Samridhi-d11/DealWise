import type { ReactNode } from 'react';
import { ShoppingBag } from 'lucide-react';
import art from './shopping.svg';
import './auth.css';

export function AuthLayout({ children }: { children: ReactNode }) {
  return (
    <main className="dw-signup">
      <aside>
        <div className="dw-brand">
          <ShoppingBag size={31} strokeWidth={2.4} />
          DealWise
        </div>
        <div className="dw-intro">
          <h2>
            Shop smarter.
            <br />
            <em>Save more.</em>
          </h2>
          <p>Compare prices, find offers and see what you'll pay, all in one place.</p>
        </div>
        <img src={art} alt="" />
      </aside>
      <section>{children}</section>
    </main>
  );
}
