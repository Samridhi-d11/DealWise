import { z } from 'zod';
export const loginSchema = z.object({
  email: z
    .string()
    .trim()
    .min(1, 'Enter your email address.')
    .max(256)
    .email('Enter a valid email address.'),
  password: z.string().min(1, 'Enter your password.').max(128),
  rememberMe: z.boolean(),
});
export type Credentials = z.infer<typeof loginSchema>;
