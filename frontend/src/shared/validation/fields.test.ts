import { expect, test } from 'vitest';
import { schema } from '@/features/registration/validation/registration';
import { schema as addressSchema } from '@/features/addresses/validation/addressFormSchema';
import { mobileDigits, pinDigits } from './text';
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
  expect(problems({ fullName: 'क्\u200Dष शर्मा' })).toEqual([]);
  expect(problems({ addressLine1: 'C/o Asha, #12-A (1st floor)' })).toEqual([]);
});
test.each([
  [{ fullName: '' }, 'Enter your full name.'],
  [{ fullName: '123' }, 'Use letters only, without numbers or symbols.'],
  [{ fullName: 'Asha 2' }, 'Use letters only, without numbers or symbols.'],
  [{ fullName: '--' }, 'Use your name, with letters.'],
  [{ fullName: 'A' }, 'Use at least 2 characters.'],
  [{ email: 'a..b@example.in' }, 'Enter a valid email address.'],
  [{ mobile: '90000abcde' }, 'Enter a 10-digit Indian mobile number.'],
  [{ password: 'alllower1!' }, 'Include uppercase, lowercase, a number and a symbol.'],
  [{ password: 'Password@123' }, 'This password is easy to guess. Choose a different one.'],
  [{ password: 'P@ssw0rd1' }, 'This password is easy to guess. Choose a different one.'],
  [{ addressLine2: '<b>' }, 'Use letters, numbers and common address punctuation only.'],
  [{ addressLine2: '--' }, 'Include letters or numbers, or leave it blank.'],
  [{ email: '' }, 'Enter your email address.'],
  [{ email: 'shopper@example' }, 'Enter a valid email address.'],
  [{ mobile: '' }, 'Enter your mobile number.'],
  [{ mobile: '1234567890' }, 'Enter a 10-digit Indian mobile number.'],
  [{ password: '' }, 'Enter a password.'],
  [{ confirmPassword: '' }, 'Confirm your password.'],
  [{ addressLine1: '--' }, 'Enter a house, flat or building.'],
  [{ city: 'Sector 5' }, 'Use letters only, without numbers.'],
  [{ city: '--' }, 'Enter a city name, with letters.'],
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
test('Keeps only digits, and drops a pasted country code or leading zero', () => {
  const pasted = ['+91 90000-00000', '09000000000', '9000x00000', '90000000001', '9190000000'];
  expect(pasted.map(mobileDigits)).toEqual([
    '9000000000',
    '9000000000',
    '900000000',
    '9000000000',
    '9190000000',
  ]);
  expect(pinDigits('560 001x9')).toBe('560001');
});
test('Allows districts with numbers and ignores a label that will not be saved', () => {
  const address = {
    ...good,
    district: 'North 24 Parganas',
    customLabel: '<x>',
    makeDefault: false,
  };
  expect(addressSchema.safeParse(address).success).toBe(true);
  expect(addressSchema.safeParse({ ...address, district: '24' }).success).toBe(false);
  expect(addressSchema.safeParse({ ...address, addressType: 'Other' }).success).toBe(false);
});
