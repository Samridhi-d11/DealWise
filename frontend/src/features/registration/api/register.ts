import { isAxiosError } from 'axios';
import { httpClient } from '@/shared/api/httpClient';
import type { Registration } from '../validation/registration';

export async function registerAccount(data: Registration) {
  const { confirmPassword, addressType, ...fields } = data;
  if (confirmPassword !== fields.password) return 'invalid';
  try {
    const result = await httpClient.post('auth/register', {
      ...fields,
      addressType: { Home: 1, Office: 2, Other: 3 }[addressType],
    });
    return result.status === 201 ? 'created' : 'failed';
  } catch (error) {
    if (isAxiosError(error) && error.response?.status === 409) return 'duplicate';
    if (isAxiosError(error) && error.response?.status === 400) return 'invalid';
    return 'failed';
  }
}
