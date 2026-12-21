import { lazy, Suspense } from 'react';
import { Link, Route, Routes } from 'react-router-dom';
import { SystemLayout } from './layouts/SystemLayout';

const SignupPage = lazy(() => import('@/features/registration/pages/SignupPage'));
const ConnectionPage = lazy(() => import('@/features/system/ConnectionPage'));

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
        <Route element={<SystemLayout />}>
          <Route index element={<ConnectionPage />} />
          <Route
            path="*"
            element={
              <>
                <h1 className="mb-4 text-3xl font-bold">Page not found</h1>
                <Link to="/" className="underline">
                  Return to connection overview
                </Link>
              </>
            }
          />
        </Route>
      </Routes>
    </Suspense>
  );
}
