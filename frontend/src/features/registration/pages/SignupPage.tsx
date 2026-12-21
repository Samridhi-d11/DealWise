import { ArrowLeft, ArrowRight, Check, CheckCircle2 } from 'lucide-react';
import { FormProvider } from 'react-hook-form';
import { Button } from '@/shared/components/ui/button';
import { PersonalDetails } from '../components/PersonalDetails';
import { AddressDetails } from '../components/AddressDetails';
import { useSignup } from '../hooks/useSignup';
import { AuthLayout } from '@/app/layouts/AuthLayout';
import { Link } from 'react-router-dom';

function Progress({ first }: { first: boolean }) {
  return (
    <ol aria-label="Signup progress">
      <li aria-current={first ? 'step' : undefined}>
        <b>{first ? '1' : <Check size={16} />}</b>Personal details
      </li>
      <li aria-current={first ? undefined : 'step'} className={first ? 'pending' : ''}>
        <b>2</b>Delivery address
      </li>
    </ol>
  );
}

export default function SignupPage() {
  const { form, step, advance, back, submit } = useSignup();
  const { isSubmitting, errors } = form.formState;
  const first = step === 1;
  const action = first ? 'Continue' : 'Create account';
  return (
    <AuthLayout>
      <title>Sign up · DealWise</title>

      {step === 3 ? (
        <div role="status" className="dw-success">
          <CheckCircle2 size={52} />
          <h1 id="signup-title" tabIndex={-1}>
            Account created
          </h1>
          <p>Your default delivery address has been saved.</p>
          <Button asChild className="mt-6">
            <Link to="/login">Log in</Link>
          </Button>
        </div>
      ) : (
        <FormProvider {...form}>
          <form
            noValidate
            onSubmit={(event) => {
              event.preventDefault();
              if (first) void advance();
              else void submit();
            }}
          >
            <Progress first={first} />
            <h1 tabIndex={-1} id="signup-title">
              {first ? 'Create your account' : 'Delivery address'}
            </h1>
            <p>
              {first
                ? 'Enter your details to get started.'
                : 'We’ll use this as your default delivery address.'}
            </p>
            {first ? <PersonalDetails /> : <AddressDetails />}
            {errors.root?.message && (
              <p role="alert" className="dw-error">
                {errors.root.message}
              </p>
            )}
            <div className="dw-actions">
              {!first && (
                <Button type="button" disabled={isSubmitting} variant="outline" onClick={back}>
                  <ArrowLeft size={17} />
                  Back
                </Button>
              )}
              <Button type="submit" className="grow" disabled={isSubmitting}>
                {isSubmitting ? 'Creating account…' : action}
                <ArrowRight size={18} />
              </Button>
            </div>
            <p className="dw-link">
              Already have an account? <Link to="/login">Log in</Link>
            </p>
          </form>
        </FormProvider>
      )}
    </AuthLayout>
  );
}
