import { z } from 'zod';
const messages: Record<string, string> = {
  DUPLICATE_ADDRESS: 'This address is already saved in your account.',
  LAST_ADDRESS: 'Keep at least one saved address.',
  ADDRESS_NOT_FOUND: 'Address unavailable. Close and refresh your list.',
  DEFAULT_REPLACEMENT_REQUIRED: 'Select a new default address.',
  ADDRESS_CONFLICT: 'Your list changed. Refresh it and try again.',
};
export function feedback(error: unknown) {
  const result = z
    .object({ status: z.union([z.number(), z.string()]), code: z.string().optional() })
    .safeParse(error);
  if (!result.success) return 'Could not confirm this change. Refresh your list before retrying.';
  const { status, code } = result.data;
  if (code && Object.hasOwn(messages, code)) return messages[code] ?? 'Refresh and retry.';
  if (status === 400) return 'Check the address fields and try again.';
  if (status === 429) return 'Too many requests. Please wait a minute and try again.';
  return 'Could not confirm this change. Refresh your list before retrying.';
}
