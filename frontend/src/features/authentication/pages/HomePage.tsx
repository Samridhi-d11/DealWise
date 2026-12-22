import { Search, UserRound } from 'lucide-react';
import { Link } from 'react-router-dom';
import { Button } from '@/shared/components/ui/button';
import { AuthLayout } from '@/app/layouts/AuthLayout';
import type { Profile } from '../sessionSlice';
import { LogoutButton } from '../components/LogoutButton';

export function HomePage({ user }: { user: Profile }) {
  return (
    <AuthLayout>
      <title>Home · DealWise</title>
      <div className="dw-success wrap-anywhere">
        <h1>Welcome, {user.fullName}</h1>
        <p>You’re logged in as {user.email}.</p>
        <div className="mt-7 flex flex-wrap gap-3">
          <Button asChild>
            <Link to="/search">
              <Search size={17} />
              Compare prices
            </Link>
          </Button>
          <Button asChild variant="outline">
            <Link to="/profile">
              <UserRound size={17} />
              My profile
            </Link>
          </Button>
          <LogoutButton />
        </div>
      </div>
    </AuthLayout>
  );
}
