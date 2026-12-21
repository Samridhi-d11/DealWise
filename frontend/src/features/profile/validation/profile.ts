import { z } from 'zod';
import { fullName, mobile, password } from '@/shared/validation/account';

export const detailsSchema = z.object({ fullName, mobile });
export type Details = z.infer<typeof detailsSchema>;

export const passwordSchema = z
  .object({
    currentPassword: z.string().min(1, 'Enter your current password.').max(128),
    newPassword: password,
    confirmPassword: z.string().min(1, 'Confirm your new password.'),
  })
  .refine((v) => v.currentPassword !== v.newPassword, {
    path: ['newPassword'],
    message: 'Choose a different password.',
  })
  .refine((v) => v.newPassword === v.confirmPassword, {
    path: ['confirmPassword'],
    message: 'Passwords do not match.',
  });
export type PasswordFields = z.infer<typeof passwordSchema>;
