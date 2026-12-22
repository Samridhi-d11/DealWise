import { useState } from 'react';
import { Link } from 'react-router-dom';
import {
  ArrowLeft,
  CheckCircle2,
  ChevronRight,
  KeyRound,
  MapPin,
  Mail,
  Phone,
  Pencil,
  ShoppingBag,
  UserRound,
} from 'lucide-react';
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
      <header>
        <nav>
          <Link className="dw-brand" to="/home">
            <ShoppingBag size={29} />
            DealWise
          </Link>
          <Link className="profile-home" to="/home">
            <ArrowLeft size={17} />
            Back to home
          </Link>
        </nav>
      </header>
      <main>
        <h1>My profile</h1>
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
        <section className="profile-body">
          <h2>Delivery addresses</h2>
          <div className="profile-row profile-security">
            <span>
              <MapPin size={18} />
              Saved addresses
            </span>
            <Link className="profile-home" to="/addresses">
              Manage addresses
              <ChevronRight size={17} />
            </Link>
          </div>
        </section>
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
