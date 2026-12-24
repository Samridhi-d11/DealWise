import { Field } from '@/shared/components/Field';
import { useRecheck } from '@/shared/hooks/useRecheck';

export function PersonalDetails() {
  useRecheck('password', 'confirmPassword');
  return (
    <div className="dw-fields">
      <Field
        wide
        name="fullName"
        label="Full name"
        placeholder="Enter your full name"
        autoComplete="name"
      />
      <Field
        name="email"
        label="Email address"
        placeholder="you@example.com"
        type="email"
        autoComplete="email"
      />
      <Field
        name="mobile"
        label="Mobile number"
        placeholder="10-digit number"
        type="tel"
        inputMode="numeric"
        autoComplete="tel-national"
        maxLength={10}
      />
      <Field
        name="password"
        label="Password"
        placeholder="Create a password"
        type="password"
        autoComplete="new-password"
      />
      <Field
        name="confirmPassword"
        label="Confirm password"
        placeholder="Confirm your password"
        type="password"
        autoComplete="new-password"
      />
      <p className="dw-wide dw-hint">
        Use 8–128 characters with uppercase and lowercase letters, a number and a symbol.
      </p>
    </div>
  );
}
