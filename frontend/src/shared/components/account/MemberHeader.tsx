import { NavLink, Link } from 'react-router-dom';
import { ShoppingBag } from 'lucide-react';
import { SkipLink } from './SkipLink';
import './catalog.css';

const links = [
  { to: '/search', label: 'Search' },
  { to: '/lists', label: 'Lists' },
  { to: '/wishlist', label: 'Wishlist' },
  { to: '/history', label: 'History' },
  { to: '/profile', label: 'Profile' },
];

export function MemberHeader() {
  return (
    <header>
      <SkipLink />
      <nav aria-label="Main">
        <Link className="dw-brand" to="/home">
          <ShoppingBag size={29} /> DealWise
        </Link>
        <ul className="dw-links">
          {links.map(({ to, label }) => (
            <li key={to}>
              <NavLink to={to}>{label}</NavLink>
            </li>
          ))}
        </ul>
      </nav>
    </header>
  );
}
