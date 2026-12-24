import { z } from 'zod';
import { addressFields, typeIds, types } from '@/shared/validation/address';
import type { Address, AddressInput } from '../types/address';
export const schema = addressFields
  .extend({
    district: z.string().trim().max(100, 'Use up to 100 characters.'),
    customLabel: z.string().trim(),
    makeDefault: z.boolean(),
  })
  .refine(
    (v) =>
      v.addressType !== 'Other' || (v.customLabel.length <= 50 && !/\p{Cc}/u.test(v.customLabel)),
    {
      path: ['customLabel'],
      message: 'Use a single line of up to 50 characters.',
    },
  );
export type Values = z.infer<typeof schema>;
function text(value?: string | null) {
  return value ?? '';
}
export function defaults(a?: Address): Values {
  if (!a)
    return {
      addressType: 'Home',
      addressLine1: '',
      addressLine2: '',
      addressLine3: '',
      addressLine4: '',
      customLabel: '',
      city: '',
      state: '',
      district: '',
      postalCode: '',
      makeDefault: false,
    };
  return {
    addressType: types[a.addressType - 1] ?? 'Home',
    addressLine1: text(a.addressLine1),
    addressLine2: text(a.addressLine2),
    addressLine3: text(a.addressLine3),
    addressLine4: text(a.addressLine4),
    city: text(a.city),
    state: text(a.state),
    district: text(a.district),
    postalCode: text(a.postalCode),
    customLabel: text(a.customLabel),
    makeDefault: false,
  };
}
export function payload(values: Values): AddressInput {
  const {
    addressType,
    customLabel,
    addressLine1,
    addressLine2,
    addressLine3,
    addressLine4,
    postalCode,
    city,
    state,
    district,
  } = values;
  return {
    addressLine1,
    addressLine2: addressLine2 || null,
    addressLine3: addressLine3 || null,
    addressLine4: addressLine4 || null,
    postalCode,
    city,
    state,
    district: district || null,
    addressType: typeIds[addressType],
    customLabel: addressType === 'Other' && customLabel ? customLabel : null,
  };
}
