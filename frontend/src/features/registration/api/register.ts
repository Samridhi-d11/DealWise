import { typeIds } from '@/shared/validation/address';
import { isAxiosError } from 'axios';
import { sessionRequest } from '@/features/authentication/api/session';
import { httpClient } from '@/shared/api/httpClient';
import type { Registration } from '../validation/registration';

export async function registerAccount(registration: Registration) {
  const { confirmPassword, addressType, ...fields } = registration;
  if (confirmPassword !== fields.password) return 'invalid';
  try {
    const result = await httpClient.post(
      'auth/register',
      { ...fields, addressType: typeIds[addressType] },
      sessionRequest,
    );
    return result.status === 201 ? 'created' : 'failed';
  } catch (error) {
    if (isAxiosError(error) && error.response?.status === 409) return 'duplicate';
    if (isAxiosError(error) && error.response?.status === 400) return 'invalid';
    return 'failed';
  }
}
