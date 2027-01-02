import { lazy, Suspense } from 'react';
import { Link, Route, Routes } from 'react-router-dom';
import { SystemLayout } from './layouts/SystemLayout';

const SessionRoutes = lazy(() => import('@/features/authentication/SessionRoutes'));
const SignupPage = lazy(() => import('@/features/registration/pages/SignupPage'));
const ConnectionPage = lazy(() => import('@/features/system/ConnectionPage'));

const memberPaths = [
  '/',
  '/login',
  '/home',
  '/profile',
  '/addresses',
  '/cards',
  '/memberships',
  '/benefits',
  '/gift-cards',
  '/search',
  '/lists',
  '/wishlist',
  '/history',
];

export function App() {
  return (
    <Suspense
      fallback={
        <p role="status" className="p-8">
          Loading DealWise…
        </p>
      }
    >
      <Routes>
        <Route path="/signup" element={<SignupPage />} />
        {memberPaths.map((path) => (
          <Route key={path} path={path} element={<SessionRoutes />} />
        ))}
        <Route path="*" element={<NotFound />} />
        <Route element={<SystemLayout />}>
          {import.meta.env.DEV && <Route path="/system" element={<ConnectionPage />} />}
        </Route>
      </Routes>
    </Suspense>
  );
}

function NotFound() {
  return (
    <main className="grid min-h-dvh place-content-center gap-4 p-8 text-center">
      <title>Page not found · DealWise</title>
      <h1 className="text-3xl font-bold">Page not found</h1>
      <p className="text-muted-foreground">There is nothing at this address.</p>
      <Link to="/home" className="font-semibold text-primary underline">
        Go to DealWise
      </Link>
    </main>
  );
}
