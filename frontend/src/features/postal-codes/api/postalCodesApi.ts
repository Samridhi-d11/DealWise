import { httpClient } from '@/shared/api/httpClient';
import { z } from 'zod';
export async function lookup(pin: string, signal: AbortSignal) {
  const result = await httpClient.get<unknown>('postal-codes/' + pin, { signal });
  return z
    .object({
      postalCode: z.literal(pin),
      district: z.string().nullable(),
      state: z.string().nullable(),
      suggestions: z.array(z.string()),
    })
    .parse(result.data);
}
