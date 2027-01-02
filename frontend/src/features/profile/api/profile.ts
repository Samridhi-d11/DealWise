import { protectedApi, sessionRequest } from '@/features/authentication/api/session';
import type { Profile } from '@/features/authentication/sessionSlice';
import type { Details, PasswordFields } from '../validation/profile';

export async function saveDetails(details: Details, original: Profile) {
  const changes: Partial<Details> = {};
  if (details.mobile !== original.mobile) changes.mobile = details.mobile;
  if (details.fullName !== original.fullName) changes.fullName = details.fullName;
  return (await protectedApi.patch<Profile>('profile', changes)).data;
}
export async function changePassword({ currentPassword, newPassword }: PasswordFields) {
  await protectedApi.post('auth/change-password', { currentPassword, newPassword }, sessionRequest);
}
