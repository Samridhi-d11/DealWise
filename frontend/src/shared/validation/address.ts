import { z } from 'zod';
import { addressText, hasLetter, hasLetterOrNumber, placeName } from './text';

export const types = ['Home', 'Office', 'Other'] as const;
export const typeIds = { Home: 1, Office: 2, Other: 3 } as const;
export const states = [
  'Andaman and Nicobar Islands',
  'Andhra Pradesh',
  'Arunachal Pradesh',
  'Assam',
  'Bihar',
  'Chandigarh',
  'Chhattisgarh',
  'Dadra and Nagar Haveli and Daman and Diu',
  'Delhi',
  'Goa',
  'Gujarat',
  'Haryana',
  'Himachal Pradesh',
  'Jammu and Kashmir',
  'Jharkhand',
  'Karnataka',
  'Kerala',
  'Ladakh',
  'Lakshadweep',
  'Madhya Pradesh',
  'Maharashtra',
  'Manipur',
  'Meghalaya',
  'Mizoram',
  'Nagaland',
  'Odisha',
  'Puducherry',
  'Punjab',
  'Rajasthan',
  'Sikkim',
  'Tamil Nadu',
  'Telangana',
  'Tripura',
  'Uttar Pradesh',
  'Uttarakhand',
  'West Bengal',
];
// Postal data can spell a state another way.
const renamed: Record<string, string> = {
  pondicherry: 'puducherry',
  orissa: 'odisha',
  uttaranchal: 'uttarakhand',
  'nct of delhi': 'delhi',
  'new delhi': 'delhi',
  'dadra and nagar haveli': 'dadra and nagar haveli and daman and diu',
  'daman and diu': 'dadra and nagar haveli and daman and diu',
};
// An unrecognised name returns '' so the shopper chooses.
export function matchState(name: string) {
  const plain = name.trim().toLowerCase().replaceAll('&', 'and').replace(/^the /, '');
  return states.find((state) => state.toLowerCase() === (renamed[plain] ?? plain)) ?? '';
}
export const validPin = /^[1-9][0-9]{5}$/;
const required = (label: string, limit = 100) =>
  z.string().trim().min(1, `Enter your ${label}.`).max(limit, `Use up to ${limit} characters.`);
const characters = 'Use letters, numbers and common address punctuation only.';
export const optionalText = (limit: number) =>
  z
    .string()
    .trim()
    .max(limit, `Use up to ${limit} characters.`)
    .regex(addressText, characters)
    .refine(
      (value) => !value || hasLetterOrNumber.test(value),
      'Include letters or numbers, or leave it blank.',
    );
const optionalLine = optionalText(200);
export const addressFields = z.object({
  addressLine1: required('street address', 200)
    .regex(addressText, characters)
    .regex(hasLetterOrNumber, 'Enter a house, flat or building.'),
  addressLine2: optionalLine,
  addressLine3: optionalLine,
  addressLine4: optionalLine,
  city: required('city')
    .regex(placeName, 'Use letters only, without numbers.')
    .regex(hasLetter, 'Enter a city name, with letters.'),
  state: z.string().trim().min(1, 'Choose your state or UT.').max(100, 'Use up to 100 characters.'),
  postalCode: z
    .string()
    .trim()
    .min(1, 'Enter your PIN code.')
    .regex(validPin, 'Enter a valid six-digit PIN code.'),
  addressType: z.enum(types),
});
