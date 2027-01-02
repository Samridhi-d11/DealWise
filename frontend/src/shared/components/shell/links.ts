import {
  BadgeCheck,
  CreditCard,
  Gift,
  Heart,
  History,
  House,
  ListChecks,
  MapPin,
  Percent,
  Search,
  UserRound,
  type LucideIcon,
} from 'lucide-react';

type Group = {
  name: string;
  links: { to: string; label: string; icon: LucideIcon; tab?: true }[];
};
// Links marked as tabs form the bottom bar on small screens. The profile page links to the rest.
export const groups: Group[] = [
  {
    name: 'Shop',
    links: [
      { to: '/home', label: 'Home', icon: House, tab: true },
      { to: '/search', label: 'Compare', icon: Search, tab: true },
      { to: '/lists', label: 'Lists', icon: ListChecks, tab: true },
      { to: '/wishlist', label: 'Wishlist', icon: Heart, tab: true },
      { to: '/history', label: 'History', icon: History },
    ],
  },
  {
    name: 'Wallet',
    links: [
      { to: '/cards', label: 'Cards', icon: CreditCard },
      { to: '/memberships', label: 'Memberships', icon: BadgeCheck },
      { to: '/benefits', label: 'Benefits', icon: Percent },
      { to: '/gift-cards', label: 'Gift cards', icon: Gift },
    ],
  },
  {
    name: 'Account',
    links: [
      { to: '/addresses', label: 'Addresses', icon: MapPin },
      { to: '/profile', label: 'Profile', icon: UserRound, tab: true },
    ],
  },
];
