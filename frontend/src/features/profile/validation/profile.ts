import { z } from 'zod';
import { fullName, mobile, password, passwordsMatch } from '@/shared/validation/account';

export const detailsSchema = z.object({ fullName, mobile });
export type Details = z.infer<typeof detailsSchema>;

export const passwordSchema = z
  .object({
    currentPassword: z
      .string()
      .min(1, 'Enter your current password.')
      .max(128, 'Use up to 128 characters.'),
    newPassword: password,
    confirmPassword: z.string().min(1, 'Confirm your new password.'),
  })
  .refine((fields) => fields.currentPassword !== fields.newPassword, {
    path: ['newPassword'],
    message: 'Choose a different password.',
  })
  .refine((fields) => fields.newPassword === fields.confirmPassword, passwordsMatch);
export type PasswordFields = z.infer<typeof passwordSchema>;
