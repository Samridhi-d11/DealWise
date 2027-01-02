import { z } from 'zod';
import { hasLetter, personName } from './text';

export const fullName = z
  .string()
  .trim()
  .min(1, 'Enter your full name.')
  .max(150, 'Use up to 150 characters.')
  .regex(personName, 'Use letters only, without numbers or symbols.')
  .regex(hasLetter, 'Use your name, with letters.')
  .min(2, 'Use at least 2 characters.');
export const email = z
  .string()
  .trim()
  .min(1, 'Enter your email address.')
  .max(256, 'Use up to 256 characters.')
  .regex(
    /^[a-zA-Z0-9_+-]+(\.[a-zA-Z0-9_+-]+)*@([a-zA-Z0-9-]+\.)+[a-zA-Z]{2,}$/,
    'Enter a valid email address.',
  );
export const mobile = z
  .string()
  .trim()
  .min(1, 'Enter your mobile number.')
  .regex(/^[6-9][0-9]{9}$/, 'Enter a 10-digit Indian mobile number.');

export const passwordRules = [
  { label: '8 to 128 characters', met: (v: string) => v.length >= 8 && v.length <= 128 },
  { label: 'An uppercase letter', met: (v: string) => /[A-Z]/.test(v) },
  { label: 'A lowercase letter', met: (v: string) => /[a-z]/.test(v) },
  { label: 'A number', met: (v: string) => /[0-9]/.test(v) },
  { label: 'A symbol, such as # or !', met: (v: string) => /[^a-zA-Z0-9\s]/.test(v) },
] as const;

// Compared after digits and symbols are removed, so "Password@123" and "P@ssw0rd1" are caught.
// The same words are in backend/src/DealWise.Application/Accounts/AccountRules.cs.
const commonWords = [
  'password',
  'passwrd',
  'pssword',
  'psswrd',
  'qwerty',
  'welcome',
  'admin',
  'abc',
  'abcd',
  'test',
  'user',
  'login',
  'letmein',
  'iloveyou',
  'india',
  'dealwise',
];
const isCommon = (value: string) =>
  commonWords.includes(value.replace(/[^a-zA-Z]/g, '').toLowerCase());

export const password = z
  .string()
  .min(1, 'Enter a password.')
  .min(8, 'Use at least 8 characters.')
  .max(128, 'Use up to 128 characters.')
  .refine(
    (value) => passwordRules.every((rule) => rule.met(value)),
    'Include uppercase, lowercase, a number and a symbol.',
  )
  .refine((value) => !isCommon(value), 'This password is easy to guess. Choose a different one.');

export const passwordsMatch = {
  path: ['confirmPassword'],
  message: 'Passwords do not match.',
  // Shown as soon as both are typed, even while other fields still need work.
  when: ({ value }: { value: unknown }) =>
    typeof value === 'object' &&
    value !== null &&
    'confirmPassword' in value &&
    Boolean(value.confirmPassword),
};
