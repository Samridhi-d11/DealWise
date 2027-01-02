import { z } from 'zod';

// Looser than signup, so an account made under older rules can still log in.
const email = z
  .string()
  .trim()
  .min(1, 'Enter your email address.')
  .max(256, 'Use up to 256 characters.')
  .regex(/^[^\s@]+@[^\s@]+\.[^\s@]+$/, 'Enter a valid email address.');

export const loginSchema = z.object({
  email,
  password: z.string().min(1, 'Enter your password.').max(128, 'Use up to 128 characters.'),
  rememberMe: z.boolean(),
});
export type Credentials = z.infer<typeof loginSchema>;
