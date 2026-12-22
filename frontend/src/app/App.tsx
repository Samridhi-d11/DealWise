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
        <Route element={<SystemLayout />}>
          {import.meta.env.DEV && <Route path="/system" element={<ConnectionPage />} />}
          <Route
            path="*"
            element={
              <>
                <h1 className="mb-4 text-3xl font-bold">Page not found</h1>
                <Link to={import.meta.env.DEV ? '/system' : '/login'} className="underline">
                  {import.meta.env.DEV ? 'Return to connection overview' : 'Log in'}
                </Link>
              </>
            }
          />
        </Route>
      </Routes>
    </Suspense>
  );
}
