import { useNavigate } from 'react-router-dom';
import { LogoutButton } from '@/features/authentication/components/LogoutButton';
import type { Profile } from '@/features/authentication/sessionSlice';
import { SearchBox } from '@/features/search/components/SearchBox';
import { RecentSearches } from '@/features/saved/components/RecentSearches';
import { ListsTile } from '../components/ListsTile';
import { SetupSteps } from '../components/SetupSteps';
import { WalletFan } from '../components/WalletFan';
import { WishlistTile } from '../components/WishlistTile';
import './home.css';

export function HomePage({ user }: { user: Profile }) {
  const navigate = useNavigate();
  return (
    <div className="dw-profile dw-cards dw-home">
      <title>Home · DealWise</title>
      <main>
        <div className="dw-hero">
          <div>
            <h1 tabIndex={-1}>Welcome, {user.fullName}</h1>
            <p>
              Tell us what you’re buying. We’ll find the cheapest store and the best way to pay.
            </p>
            <SearchBox
              initial=""
              search={(text) => void navigate(`/search?q=${encodeURIComponent(text)}`)}
            />
            <RecentSearches />
          </div>
          <WalletFan />
        </div>
        <SetupSteps />
        <div className="dw-home-tiles">
          <ListsTile />
          <WishlistTile />
        </div>
        <footer className="dw-home-end">
          <p>You’re logged in as {user.email}.</p>
          <LogoutButton />
        </footer>
      </main>
    </div>
  );
}
