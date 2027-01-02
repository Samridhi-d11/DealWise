import { ArrowRight } from 'lucide-react';
import { isAxiosError } from 'axios';
import { useForm, FormProvider } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { useDispatch, useSelector } from 'react-redux';
import type { RootState } from '@/app/store/store';
import { useLocation } from 'react-router-dom';
import { Button } from '@/shared/components/ui/button';
import { AuthTabs } from '@/app/layouts/AuthTabs';
import { AuthLayout } from '@/app/layouts/AuthLayout';
import { Field } from '@/shared/components/Field';
import { loginSchema, type Credentials } from '../validation/login';
import { login } from '../api/session';
import { signedIn } from '../sessionSlice';

export function LoginPage() {
  const changed = useLocation().state === 'password-changed';
  const expired = useSelector((state: RootState) => state.session.expired);
  const dispatch = useDispatch();
  const form = useForm<Credentials>({
    mode: 'onTouched',
    resolver: zodResolver(loginSchema),
    defaultValues: { rememberMe: false },
  });
  const {
    register,
    formState: { errors, isSubmitting },
  } = form;
  async function submit(credentials: Credentials) {
    try {
      dispatch(signedIn(await login(credentials)));
    } catch (error) {
      form.setError('root', { message: failure(error) });
    }
  }
  return (
    <AuthLayout narrow>
      <title>Log in · DealWise</title>
      <FormProvider {...form}>
        <form
          noValidate
          onSubmit={(event) => {
            void form.handleSubmit(submit)(event);
          }}
        >
          <AuthTabs />
          <h1>Welcome back</h1>
          <p>Log in to see your cards, lists and saved prices.</p>
          <Notice changed={changed} expired={expired} />
          <div className="dw-fields">
            <Field
              wide
              name="email"
              autoComplete="email"
              type="email"
              label="Email address"
              placeholder="you@example.com"
            />
            <Field
              wide
              name="password"
              autoComplete="current-password"
              type="password"
              label="Password"
              placeholder="Enter your password"
            />
            <div className="dw-wide">
              <label className="dw-remember">
                <input type="checkbox" {...register('rememberMe')} /> Remember me
              </label>
            </div>
          </div>
          {errors.root?.message && (
            <p className="dw-error" role="alert">
              {errors.root.message}
            </p>
          )}
          <div className="dw-actions">
            <Button className="grow" disabled={isSubmitting}>
              {isSubmitting ? 'Logging in…' : 'Log in'}
              <ArrowRight size={18} />
            </Button>
          </div>
        </form>
      </FormProvider>
    </AuthLayout>
  );
}

// A locked account gets the same answer as a wrong password, so the wait is always mentioned.
function failure(error: unknown) {
  const status = isAxiosError(error) ? error.response?.status : undefined;
  if (status === 401)
    return (
      'Invalid email or password. ' +
      'After five failed attempts, wait 15 minutes before trying again.'
    );
  if (status === 429) return 'Too many attempts. Wait a minute and try again.';
  return 'Unable to log in. Please try again.';
}

function Notice({ changed, expired }: { changed: boolean; expired: boolean | undefined }) {
  if (!changed && !expired) return null;
  return (
    <p role="status" className="mt-4 rounded-xl bg-muted p-3 text-sm text-primary">
      {changed
        ? 'Password updated. Log in with your new password.'
        : 'Your session ended, so nothing was saved. Log in again to continue.'}
    </p>
  );
}
