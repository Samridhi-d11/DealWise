import { protectedApi } from '@/features/authentication/api/session';
import type { Profile } from '@/features/authentication/sessionSlice';
import type { Details, PasswordFields } from '../validation/profile';

export async function saveDetails(data: Details, original: Profile) {
  const changes: Partial<Details> = {};
  if (data.mobile !== original.mobile) changes.mobile = data.mobile;
  if (data.fullName !== original.fullName) changes.fullName = data.fullName;
  return (await protectedApi.patch<Profile>('profile', changes)).data;
}
export async function changePassword({ currentPassword, newPassword }: PasswordFields) {
  await protectedApi.post(
    'auth/change-password',
    { currentPassword, newPassword },
    { headers: { 'X-DealWise': '1' } },
  );
}
