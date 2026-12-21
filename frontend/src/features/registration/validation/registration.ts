import { z } from 'zod';

const required = (label: string, limit = 100) =>
  z.string().trim().min(1, `Enter your ${label}.`).max(limit, `Use up to ${limit} characters.`);
const optionalLine = z.string().trim().max(200, 'Use up to 200 characters.');
export const personalFields = [
  'fullName',
  'email',
  'mobile',
  'password',
  'confirmPassword',
] as const;
const personal = z
  .object({
    fullName: required('full name', 150),
    email: z
      .string()
      .trim()
      .max(256)
      .regex(/^[a-zA-Z0-9_.+-]+@[a-zA-Z0-9-]+(\.[a-zA-Z0-9-]+)+$/, 'Enter a valid email address.'),
    mobile: z
      .string()
      .trim()
      .regex(/^[6-9][0-9]{9}$/, 'Enter a 10-digit Indian mobile number.'),
    password: z
      .string()
      .min(8, 'Use at least 8 characters.')
      .max(128, 'Use up to 128 characters.')
      .regex(
        /^(?=.*[a-z])(?=.*[A-Z])(?=.*[0-9])(?=.*[^a-zA-Z0-9\s])/,
        'Include uppercase, lowercase, a number and a symbol.',
      ),
    confirmPassword: z.string().min(1, 'Confirm your password.'),
  })
  .refine((v) => v.password === v.confirmPassword, {
    path: ['confirmPassword'],
    message: 'Passwords do not match.',
  });
export const schema = personal.and(
  z.object({
    addressLine1: required('street address', 200),
    addressLine2: optionalLine,
    addressLine3: optionalLine,
    addressLine4: optionalLine,
    city: required('city'),
    state: required('state'),
    postalCode: z
      .string()
      .trim()
      .regex(/^[1-9][0-9]{5}$/, 'Enter a valid six-digit PIN code.'),
    addressType: z.enum(['Home', 'Office', 'Other']),
  }),
);
export type Registration = z.infer<typeof schema>;
