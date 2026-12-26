import { z } from 'zod';
import { addressFields, optionalText, typeIds, types } from '@/shared/validation/address';
import { hasLetter } from '@/shared/validation/text';
import type { Address, AddressInput } from '../types/address';
export const schema = addressFields
  .extend({
    // Numbers stay allowed because of names such as "North 24 Parganas".
    district: optionalText(100).refine(
      (value) => !value || hasLetter.test(value),
      'Enter a district name, with letters.',
    ),
    customLabel: z.string().trim(),
    makeDefault: z.boolean(),
  })
  .superRefine((values, context) => {
    // Text left behind after switching to Home or Office is not saved, so it is not checked.
    if (values.addressType !== 'Other') return;
    const problem = optionalText(50).safeParse(values.customLabel).error?.issues[0];
    if (problem)
      context.addIssue({ code: 'custom', path: ['customLabel'], message: problem.message });
  });
export type Values = z.infer<typeof schema>;
function text(value?: string | null) {
  return value ?? '';
}
export function defaults(address?: Address): Values {
  if (!address)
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
    addressType: types[address.addressType - 1] ?? 'Home',
    addressLine1: text(address.addressLine1),
    addressLine2: text(address.addressLine2),
    addressLine3: text(address.addressLine3),
    addressLine4: text(address.addressLine4),
    city: text(address.city),
    state: text(address.state),
    district: text(address.district),
    postalCode: text(address.postalCode),
    customLabel: text(address.customLabel),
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
