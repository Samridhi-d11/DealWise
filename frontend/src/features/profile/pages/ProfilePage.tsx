import { useState } from 'react';
import { Link } from 'react-router-dom';
import {
  CheckCircle2,
  ChevronRight,
  CreditCard,
  History,
  BadgeCheck,
  KeyRound,
  MapPin,
  Mail,
  Phone,
  Pencil,
  Percent,
  UserRound,
} from 'lucide-react';
import { BackLink } from '@/shared/components/shell/BackLink';
import { Button } from '@/shared/components/ui/button';
import { LogoutButton } from '@/features/authentication/components/LogoutButton';
import type { Profile } from '@/features/authentication/sessionSlice';
import { EditDetails } from '../components/EditDetails';
import { ChangePassword } from '../components/ChangePassword';
import './profile.css';

function initials(name: string) {
  const words = name.trim().split(/\s+/);
  return [words[0], words.length > 1 ? words.at(-1) : undefined]
    .map((word) => Array.from(word ?? '')[0])
    .join('')
    .toUpperCase();
}

function Details({ user }: { user: Profile }) {
  return (
    <dl className="profile-details">
      <div>
        <dt>
          <UserRound />
          Full name
        </dt>
        <dd>{user.fullName}</dd>
      </div>
      <div>
        <dt>
          <Mail />
          Email address
        </dt>
        <dd>{user.email}</dd>
      </div>
      <div>
        <dt>
          <Phone />
          Mobile number
        </dt>
        <dd>+91 {user.mobile}</dd>
      </div>
    </dl>
  );
}

export function ProfilePage({ user }: { user: Profile }) {
  const [mode, setMode] = useState<'view' | 'edit' | 'password' | 'saved'>('view');
  const editing = mode === 'edit';
  const changing = mode === 'password';
  const cancel = () => setMode('view');
  return (
    <div className="dw-profile">
      <title>My profile · DealWise</title>
      <main>
        <BackLink to="/home">Back to home</BackLink>
        <h1 tabIndex={-1}>My profile</h1>
        <p className="text-muted-foreground">Manage your personal information and password.</p>
        {mode === 'saved' && (
          <p role="status" className="profile-saved">
            <CheckCircle2 size={18} />
            Profile updated.
          </p>
        )}
        <section>
          <div className="profile-summary">
            <span aria-hidden="true">{initials(user.fullName)}</span>
            <div className="min-w-0">
              <strong>{user.fullName}</strong>
              <p>{user.email}</p>
            </div>
          </div>
          <div className="profile-body">
            <div className="profile-row">
              <h2>Personal information</h2>
              {!editing && (
                <Button
                  variant="outline"
                  className="py-2"
                  onClick={() => setMode('edit')}
                  disabled={changing}
                >
                  <Pencil size={15} />
                  Edit
                </Button>
              )}
            </div>
            {editing ? (
              <EditDetails user={user} cancel={cancel} saved={() => setMode('saved')} />
            ) : (
              <Details user={user} />
            )}
          </div>
        </section>
        <ProfileLinks />
        <section className="profile-body">
          <h2>{changing ? 'Change password' : 'Security'}</h2>
          {changing ? (
            <ChangePassword cancel={cancel} />
          ) : (
            <div className="profile-row profile-security">
              <span>
                <KeyRound size={18} />
                Password
              </span>
              <button type="button" disabled={editing} onClick={() => setMode('password')}>
                Change password
                <ChevronRight size={17} />
              </button>
            </div>
          )}
        </section>
        <LogoutButton disabled={editing || changing} />
      </main>
    </div>
  );
}

function ProfileLinks() {
  return (
    <div className="dw-shortcuts">
      {[
        {
          heading: 'My Cards',
          icon: CreditCard,
          label: 'Credit and debit cards',
          to: '/cards',
          action: 'Manage cards',
        },
        {
          heading: 'My Memberships',
          icon: BadgeCheck,
          label: 'Shopping memberships',
          to: '/memberships',
          action: 'Manage memberships',
        },
        {
          heading: 'Card benefits',
          icon: Percent,
          label: 'What each card can earn',
          to: '/benefits',
          action: 'Check benefits',
        },
        {
          heading: 'Search history',
          icon: History,
          label: 'Products you looked up',
          to: '/history',
          action: 'Open history',
        },
        {
          heading: 'Delivery addresses',
          icon: MapPin,
          label: 'Saved addresses',
          to: '/addresses',
          action: 'Manage addresses',
        },
      ].map(({ heading, icon: Icon, label, to, action }) => (
        <section className="profile-body" key={to}>
          <h2>{heading}</h2>
          <div className="profile-row profile-security">
            <span>
              <Icon size={18} />
              {label}
            </span>
            <Link className="profile-home" to={to}>
              {action}
              <ChevronRight size={17} />
            </Link>
          </div>
        </section>
      ))}
    </div>
  );
}
