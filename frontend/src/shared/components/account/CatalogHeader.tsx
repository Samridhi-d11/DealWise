import { Link } from 'react-router-dom';
import { ArrowLeft, ShoppingBag } from 'lucide-react';
import { SkipLink } from './SkipLink';
import './catalog.css';

export function CatalogHeader() {
  return (
    <header>
      <SkipLink />
      <nav>
        <Link className="dw-brand" to="/home">
          <ShoppingBag size={29} /> DealWise
        </Link>
        <Link className="profile-home" to="/profile">
          <ArrowLeft size={17} /> Back to profile
        </Link>
      </nav>
    </header>
  );
}
