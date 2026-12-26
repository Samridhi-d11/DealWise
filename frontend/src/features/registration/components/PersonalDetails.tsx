import { Field } from '@/shared/components/Field';
import { PasswordRules } from '@/shared/components/PasswordRules';
import { mobileDigits } from '@/shared/validation/text';

export function PersonalDetails() {
  return (
    <div className="dw-fields">
      <Field
        wide
        name="fullName"
        label="Full name"
        placeholder="Enter your full name"
        autoComplete="name"
        maxLength={150}
      />
      <Field
        name="email"
        label="Email address"
        placeholder="you@example.com"
        type="email"
        autoComplete="email"
        maxLength={256}
      />
      <Field
        name="mobile"
        label="Mobile number"
        placeholder="10-digit number"
        type="tel"
        inputMode="numeric"
        autoComplete="tel-national"
        clean={mobileDigits}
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
      <PasswordRules name="password" />
    </div>
  );
}
