import { z } from 'zod';
export const fullName = z
  .string()
  .trim()
  .min(1, 'Enter your full name.')
  .max(150, 'Use up to 150 characters.')
  .regex(/\p{L}/u, 'Use your name, with letters.');
export const mobile = z
  .string()
  .trim()
  .regex(/^[6-9][0-9]{9}$/, 'Enter a 10-digit Indian mobile number.');
export const password = z
  .string()
  .min(8, 'Use at least 8 characters.')
  .max(128, 'Use up to 128 characters.')
  .regex(
    /^(?=.*[a-z])(?=.*[A-Z])(?=.*[0-9])(?=.*[^a-zA-Z0-9\s])/,
    'Include uppercase, lowercase, a number and a symbol.',
  );
