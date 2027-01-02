import { ArrowLeft } from 'lucide-react';
import { Link } from 'react-router-dom';

export function BackLink({ to, children }: { to: string; children: string }) {
  return (
    <Link className="dw-back" to={to}>
      <ArrowLeft size={17} aria-hidden="true" /> {children}
    </Link>
  );
}
