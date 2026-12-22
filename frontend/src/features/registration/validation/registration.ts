import { addressFields } from '@/shared/validation/address';
import { fullName, mobile, password } from '@/shared/validation/account';
import { z } from 'zod';

export const personalFields = [
  'fullName',
  'email',
  'mobile',
  'password',
  'confirmPassword',
] as const;
const personal = z
  .object({
    fullName,
    email: z
      .string()
      .trim()
      .max(256)
      .regex(/^[a-zA-Z0-9_.+-]+@[a-zA-Z0-9-]+(\.[a-zA-Z0-9-]+)+$/, 'Enter a valid email address.'),
    mobile,
    password,
    confirmPassword: z.string().min(1, 'Confirm your password.'),
  })
  .refine((v) => v.password === v.confirmPassword, {
    path: ['confirmPassword'],
    message: 'Passwords do not match.',
  });
export const schema = personal.and(addressFields);
export type Registration = z.infer<typeof schema>;
