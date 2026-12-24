import { z } from 'zod';
import { email } from '@/shared/validation/account';

export const loginSchema = z.object({
  email,
  password: z.string().min(1, 'Enter your password.').max(128, 'Use up to 128 characters.'),
  rememberMe: z.boolean(),
});
export type Credentials = z.infer<typeof loginSchema>;
