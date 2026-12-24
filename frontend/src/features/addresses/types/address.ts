import { z } from 'zod';
import { validPin } from '@/shared/validation/address';

export const address = z.object({
  publicId: z.uuid(),
  addressType: z.union([z.literal(1), z.literal(2), z.literal(3)]),
  customLabel: z.string().nullable(),
  isDefault: z.boolean(),
  addressLine1: z.string(),
  addressLine2: z.string().nullable(),
  addressLine3: z.string().nullable(),
  addressLine4: z.string().nullable(),
  city: z.string(),
  district: z.string().nullable(),
  state: z.string(),
  postalCode: z.string().regex(validPin),
});
export type Address = z.infer<typeof address>;
export type AddressInput = Omit<Address, 'publicId' | 'isDefault'>;
export function title(a: Address) {
  if (a.addressType === 1) return 'Home';
  if (a.addressType === 2) return 'Office';
  return a.customLabel || 'Other';
}
