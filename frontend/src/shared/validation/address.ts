import { z } from 'zod';
export const types = ['Home', 'Office', 'Other'] as const;
export const typeIds = { Home: 1, Office: 2, Other: 3 } as const;
export const validPin = /^[1-9][0-9]{5}$/;
const required = (label: string, limit = 100) =>
  z.string().trim().min(1, `Enter your ${label}.`).max(limit, `Use up to ${limit} characters.`);
const optionalLine = z.string().trim().max(200, 'Use up to 200 characters.');
export const addressFields = z.object({
  addressLine1: required('street address', 200),
  addressLine2: optionalLine,
  addressLine3: optionalLine,
  addressLine4: optionalLine,
  city: required('city'),
  state: required('state'),
  postalCode: z.string().trim().regex(validPin, 'Enter a valid six-digit PIN code.'),
  addressType: z.enum(types),
});
