import { addressFields } from '@/shared/validation/address';
import { email, fullName, mobile, password, passwordsMatch } from '@/shared/validation/account';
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
  .refine((fields) => fields.password === fields.confirmPassword, passwordsMatch);
export const schema = personal.and(addressFields);
export type Registration = z.infer<typeof schema>;
