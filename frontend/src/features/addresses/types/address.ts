import { z } from 'zod';
import { typeIds, validPin } from '@/shared/validation/address';

export const address = z.object({
  publicId: z.uuid(),
  addressType: z.literal([typeIds.Home, typeIds.Office, typeIds.Other]),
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
export function title({ addressType, customLabel }: Address) {
  if (addressType === typeIds.Home) return 'Home';
  if (addressType === typeIds.Office) return 'Office';
  return customLabel || 'Other';
}
