import { addressFields } from '@/shared/validation/address';
import { email, fullName, mobile, password } from '@/shared/validation/account';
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
    email,
    mobile,
    password,
    confirmPassword: z.string().min(1, 'Confirm your password.'),
  })
  .refine((v) => v.password === v.confirmPassword, {
    path: ['confirmPassword'],
    message: 'Passwords do not match.',
    // Shown as soon as both are typed, even while other fields still need work.
    when: ({ value }) => Boolean((value as { confirmPassword?: string }).confirmPassword),
  });
export const schema = personal.and(addressFields);
export type Registration = z.infer<typeof schema>;
