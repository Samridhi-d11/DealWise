import { expect, test } from 'vitest';
import { schema } from '@/features/registration/validation/registration';
import { firstInitial } from '@/shared/utils/firstInitial';

const good = {
  fullName: 'Sample Shopper',
  email: 'shopper@example.invalid',
  mobile: '9000000000',
  password: 'Sample#123',
  confirmPassword: 'Sample#123',
  addressLine1: '12 Test Road',
  addressLine2: '',
  addressLine3: '',
  addressLine4: '',
  city: 'Test City',
  state: 'Goa',
  postalCode: '560001',
  addressType: 'Home',
};
const problems = (change: object) =>
  schema.safeParse({ ...good, ...change }).error?.issues.map((issue) => issue.message) ?? [];

test('Accepts complete details, including names with marks', () => {
  expect(problems({})).toEqual([]);
  expect(problems({ fullName: 'Zoë D’Souza-Rao Jr.' })).toEqual([]);
});
test.each([
  [{ fullName: '' }, 'Enter your full name.'],
  [{ fullName: '123' }, 'Use your name, with letters.'],
  [{ email: '' }, 'Enter your email address.'],
  [{ email: 'shopper@example' }, 'Enter a valid email address.'],
  [{ mobile: '' }, 'Enter your mobile number.'],
  [{ mobile: '1234567890' }, 'Enter a 10-digit Indian mobile number.'],
  [{ password: '' }, 'Enter a password.'],
  [{ confirmPassword: '' }, 'Confirm your password.'],
  [{ addressLine1: '--' }, 'Enter a house, flat or building.'],
  [{ city: '123' }, 'Enter a city name, with letters.'],
  [{ state: '' }, 'Choose your state or UT.'],
  [{ postalCode: '' }, 'Enter your PIN code.'],
  [{ postalCode: '012345' }, 'Enter a valid six-digit PIN code.'],
])('Explains %o', (change, message) => {
  expect(problems(change)[0]).toBe(message);
});
test('Shows different passwords even while other fields need work', () => {
  expect(problems({ email: '', confirmPassword: 'Other#1234' })).toContain(
    'Passwords do not match.',
  );
});
test('Uses the first name for the profile icon', () => {
  expect(['demo seven', ' asha ', ''].map(firstInitial)).toEqual(['D', 'A', '']);
});
