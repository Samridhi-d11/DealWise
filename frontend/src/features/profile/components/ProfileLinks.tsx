import { BadgeCheck, ChevronRight, CreditCard, Gift, History, MapPin, Percent } from 'lucide-react';
import { Link } from 'react-router-dom';

const LINKS = [
  {
    heading: 'Cards',
    icon: CreditCard,
    label: 'Credit and debit cards',
    to: '/cards',
    action: 'Manage cards',
  },
  {
    heading: 'Memberships',
    icon: BadgeCheck,
    label: 'Shopping memberships',
    to: '/memberships',
    action: 'Manage memberships',
  },
  {
    heading: 'Benefits',
    icon: Percent,
    label: 'What each card can earn',
    to: '/benefits',
    action: 'Check benefits',
  },
  {
    heading: 'Gift cards',
    icon: Gift,
    label: 'Pay less with store gift cards',
    to: '/gift-cards',
    action: 'See gift cards',
  },
  {
    heading: 'History',
    icon: History,
    label: 'Products you looked up',
    to: '/history',
    action: 'Open history',
  },
  {
    heading: 'Addresses',
    icon: MapPin,
    label: 'Saved addresses',
    to: '/addresses',
    action: 'Manage addresses',
  },
];

export function ProfileLinks() {
  return (
    <div className="dw-shortcuts">
      {LINKS.map(({ heading, icon: Icon, label, to, action }) => (
        <section className="profile-body dw-tap" key={to}>
          <h2>{heading}</h2>
          <div className="profile-row profile-security">
            <span>
              <Icon size={18} />
              {label}
            </span>
            <Link className="profile-home dw-cover" to={to}>
              {action}
              <ChevronRight size={17} />
            </Link>
          </div>
        </section>
      ))}
    </div>
  );
}
