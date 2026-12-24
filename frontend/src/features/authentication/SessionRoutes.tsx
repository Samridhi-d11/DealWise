import { lazy, useEffect, useState, type ReactNode } from 'react';
import { useDispatch, useSelector } from 'react-redux';
import { Navigate, useLocation } from 'react-router-dom';
import { isAxiosError } from 'axios';
import type { RootState } from '@/app/store/store';
import { AppShell } from '@/shared/components/shell/AppShell';
import { Button } from '@/shared/components/ui/button';
import { profile, forget } from './api/session';
import { signedIn, signedOut } from './sessionSlice';
import { ProfilePage } from '@/features/profile/pages/ProfilePage';
import { HomePage } from '@/features/home/pages/HomePage';
import { LogoutButton } from './components/LogoutButton';
import { LoginPage } from './pages/LoginPage';

const AddressesPage = lazy(() => import('@/features/addresses/pages/AddressesPage'));
const GiftCardsPage = lazy(() => import('@/features/gift-cards/pages/GiftCardsPage'));
const CardsPage = lazy(() => import('@/features/cards/pages/CardsPage'));
const MembershipsPage = lazy(() => import('@/features/memberships/pages/MembershipsPage'));
const BenefitsPage = lazy(() => import('@/features/benefits/pages/BenefitsPage'));
const SearchPage = lazy(() => import('@/features/search/pages/SearchPage'));
const ListsPage = lazy(() => import('@/features/lists/pages/ListsPage'));
const WishlistPage = lazy(() => import('@/features/saved/pages/WishlistPage'));
const HistoryPage = lazy(() => import('@/features/saved/pages/HistoryPage'));

function useRestore() {
  const dispatch = useDispatch();
  const [state, setState] = useState<'checking' | 'ready' | 'guest' | 'failed'>('checking');
  useEffect(() => {
    let current = true;
    const channel = new BroadcastChannel('dealwise-auth');
    channel.onmessage = () => {
      current = false;
      forget();
      dispatch(signedOut());
      setState('ready');
    };
    void profile()
      .then((user) => {
        if (current) {
          dispatch(signedIn(user));
          setState('ready');
        }
      })
      .catch((error: unknown) => {
        if (!current) return;
        dispatch(signedOut());
        setState(isAxiosError(error) && error.response?.status === 401 ? 'guest' : 'failed');
      });
    return () => {
      current = false;
      channel.close();
    };
  }, [dispatch]);
  return state;
}

const pages: Record<string, ReactNode> = {
  '/addresses': <AddressesPage />,
  '/cards': <CardsPage />,
  '/memberships': <MembershipsPage />,
  '/benefits': <BenefitsPage />,
  '/gift-cards': <GiftCardsPage />,
  '/search': <SearchPage />,
  '/lists': <ListsPage />,
  '/wishlist': <WishlistPage />,
  '/history': <HistoryPage />,
};

function arrival(changed: boolean | undefined, back: string | boolean, entry: string) {
  if (changed) return 'password-changed';
  if (!back) return null;
  return { from: back === true ? entry : back };
}

function memberPage(
  pathname: string,
  user: NonNullable<RootState['session']['profile']>,
  from = '/home',
) {
  if (pathname === '/login') return <Navigate to={from} replace />;
  if (pathname === '/profile') return <ProfilePage user={user} />;
  if (pathname === '/home') return <HomePage user={user} />;
  return pages[pathname] ?? <Navigate to="/home" replace />;
}

function returnPath(sent: unknown) {
  if (typeof sent !== 'object' || sent === null || !('from' in sent)) return undefined;
  return typeof sent.from === 'string' ? sent.from : undefined;
}

export default function SessionRoutes() {
  const user = useSelector((state: RootState) => state.session.profile);
  const changed = useSelector((state: RootState) => state.session.passwordChanged);
  const location = useLocation();
  const { pathname, search } = location;
  const sent: unknown = location.state;
  const expired = useSelector((state: RootState) => state.session.expired);
  // The page a signed-out visitor asked for, so that logging in can return there.
  const [entry] = useState(() => ({ pathname, from: pathname + search }));
  const state = useRestore();
  if (state === 'checking')
    return (
      <p className="p-10" role="status">
        Checking your session…
      </p>
    );
  if (state === 'failed')
    return (
      <main className="grid min-h-dvh place-content-center justify-items-center gap-4 p-8 text-center">
        <h1 className="text-3xl font-bold">DealWise</h1>
        <p role="alert">Couldn’t connect to DealWise.</p>
        <Button onClick={() => window.location.reload()}>Retry</Button>
      </main>
    );
  const from = returnPath(sent);
  if (user)
    return (
      <AppShell name={user.fullName} end={<LogoutButton />}>
        {memberPage(pathname, user, from)}
      </AppShell>
    );
  if (pathname === '/login') return <LoginPage />;
  // Remember the page when the session ended, or when a signed-out visitor asked for it.
  const back = expired ? pathname + search : state === 'guest' && pathname === entry.pathname;
  return <Navigate to="/login" replace state={arrival(changed, back, entry.from)} />;
}
