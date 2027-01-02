import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { Provider } from 'react-redux';
import { MemoryRouter } from 'react-router-dom';
import { expect, test, vi } from 'vitest';
import { App } from '@/app/App';
import { createAppStore } from '@/app/store/store';
import { protectedApi } from '@/features/authentication/api/session';
import { httpClient } from '@/shared/api/httpClient';

const email = 'shopper@example.invalid';
const password = crypto.randomUUID() + 'Aa1!';
const field = (label: string) => screen.getByLabelText(label);
const button = (name: string) => screen.getByRole('button', { name });

const account = { fullName: 'Sample Shopper', email, mobile: '9000000000' };
const home = () =>
  screen.findByRole('heading', { name: 'Welcome, Sample Shopper' }, { timeout: 3500 });

async function openSignup() {
  const user = userEvent.setup();
  const post = vi
    .spyOn(httpClient, 'post')
    .mockResolvedValue({ status: 201, data: { accessToken: crypto.randomUUID() } });
  vi.spyOn(protectedApi, 'get').mockResolvedValue({ data: account });
  vi.spyOn(protectedApi, 'request').mockRejectedValue(new Error('Home tiles are not under test'));
  render(
    <Provider store={createAppStore()}>
      <MemoryRouter initialEntries={['/signup']}>
        <App />
      </MemoryRouter>
    </Provider>,
  );
  await screen.findByRole('heading', { name: 'Create your account' }, { timeout: 3000 });
  async function fill(label: string, value: string) {
    const input = field(label);
    if (input instanceof HTMLSelectElement) return user.selectOptions(input, value);
    await user.clear(input);
    await user.paste(value);
  }
  return { user, post, fill };
}

async function delivery() {
  const ui = await openSignup();
  await ui.fill('Full name', 'Sample Shopper');
  await ui.fill('Email address', email);
  await ui.fill('Mobile number', '9000000000');
  await ui.fill('Password', password);
  await ui.fill('Confirm password', password);
  await ui.user.click(button('Continue'));
  await screen.findByLabelText('Address line 1');
  return ui;
}

async function ready() {
  const ui = await delivery();
  await ui.fill('Address line 1', 'Fixture');
  await ui.fill('City', 'Test City');
  await ui.fill('State', 'Kerala');
  await ui.fill('PIN code', '560001');
  return ui;
}

test('DW-016-AC01 | incomplete or invalid personal details stay on the first step', async () => {
  const { user, post, fill } = await openSignup();
  await user.click(button('Continue'));
  expect(await screen.findByText('Enter your full name.')).toBeVisible();
  await fill('Email address', 'invalid');
  await fill('Mobile number', '1234567890');
  await fill('Password', password);
  await fill('Confirm password', password + 'x');
  await user.click(button('Continue'));
  expect(await screen.findByText('Passwords do not match.')).toBeVisible();
  expect(field('Email address')).toBeInvalid();
  expect(field('Mobile number')).toBeInvalid();
  expect(post).not.toHaveBeenCalled();
});

test('DW-016-AC02 | keyboard users can reveal and hide the password independently', async () => {
  const { user, fill } = await openSignup();
  await fill('Password', password);
  await user.tab();
  expect(button('Show password')).toHaveFocus();
  await user.keyboard('{Enter}');
  expect(field('Password')).toHaveAttribute('type', 'text');
  expect(field('Confirm password')).toHaveAttribute('type', 'password');
  await user.keyboard('{Enter}');
  expect(field('Password')).toHaveAttribute('type', 'password');
});

test('DW-016-AC03 | Back and Continue retain both steps', async () => {
  const { user } = await ready();
  await user.selectOptions(field('Address type'), 'Other');
  await user.click(button('Back'));
  expect(field('Email address')).toHaveValue(email);
  await user.click(button('Continue'));
  expect(await screen.findByLabelText('Address type')).toHaveValue('Other');
  expect(field('PIN code')).toHaveValue('560001');
});

test('DW-016-AC04 | required address and six-digit PIN are checked before sending', async () => {
  const { user, post, fill } = await delivery();
  await fill('PIN code', '012345');
  await user.click(button('Create account'));
  expect(await screen.findByText('Enter a valid six-digit PIN code.')).toBeVisible();
  for (const label of ['Address line 1', 'City', 'State']) expect(field(label)).toBeInvalid();
  expect(post).not.toHaveBeenCalled();
});

test('DW-016-AC05 | valid signup is sent once without confirmation, then logs the customer in', async () => {
  const { user, post } = await ready();
  await user.selectOptions(field('Address type'), 'Office');
  let finish: () => void = () => undefined;
  const pending = new Promise<{ status: number }>((resolve) => {
    finish = () => resolve({ status: 201 });
  });
  post.mockReturnValueOnce(pending);
  await user.dblClick(button('Create account'));
  expect(button('Creating account…')).toBeDisabled();
  expect(button('Back')).toBeDisabled();
  expect(post).toHaveBeenCalledTimes(1);
  expect(post).toHaveBeenCalledWith(
    'auth/register',
    expect.objectContaining({ email, addressType: 2, postalCode: '560001' }),
    { headers: { 'X-DealWise': '1' } },
  );
  expect(post.mock.calls[0]?.[1]).not.toHaveProperty('confirmPassword');
  finish();
  expect(await home()).toBeVisible();
  expect(post).toHaveBeenLastCalledWith(
    'auth/login',
    { email, password, rememberMe: false },
    { headers: { 'X-DealWise': '1' } },
  );
});

test('DW-016-AC06 | duplicate email can be corrected without retyping the address', async () => {
  const { user, post, fill } = await ready();
  post.mockRejectedValueOnce({ isAxiosError: true, response: { status: 409 } });
  await user.click(button('Create account'));
  expect(await screen.findByText('This email is already registered.')).toBeVisible();
  await waitFor(() =>
    expect(screen.getByRole('heading', { name: 'Create your account' })).toHaveFocus(),
  );
  await fill('Email address', 'second@example.invalid');
  await user.click(button('Continue'));
  expect(await screen.findByLabelText('City')).toHaveValue('Test City');
  await user.click(button('Create account'));
  expect(await home()).toBeVisible();
});

test('DW-016-AC07 | a network error leaves the form available for retry', async () => {
  const { user, post } = await ready();
  post.mockRejectedValueOnce(new Error('offline'));
  await user.click(button('Create account'));
  expect(await screen.findByRole('alert')).toHaveTextContent('Check your connection');
  expect(field('Address type')).toHaveValue('Home');
  await user.click(button('Create account'));
  expect(await home()).toBeVisible();
  expect(post.mock.calls.map(([url]) => url)).toEqual([
    'auth/register',
    'auth/register',
    'auth/login',
  ]);
});

test('A created account can still log in by hand when the automatic login fails', async () => {
  const { user, post } = await ready();
  post
    .mockResolvedValueOnce({ status: 201 })
    .mockRejectedValueOnce({ isAxiosError: true, response: { status: 503 } });
  await user.click(button('Create account'));
  expect(await screen.findByRole('status')).toHaveTextContent('Account created');
  expect(screen.getByRole('link', { name: 'Log in' })).toHaveAttribute('href', '/login');
  expect(post).toHaveBeenCalledTimes(2);
});

test('The mobile field takes digits only and password rules tick off while typing', async () => {
  const { user, fill } = await openSignup();
  await user.type(field('Mobile number'), '90a00-0b0000099');
  expect(field('Mobile number')).toHaveValue('9000000000');
  await fill('Full name', 'Asha 2');
  await user.tab();
  expect(await screen.findByText('Use letters only, without numbers or symbols.')).toBeVisible();
  await user.type(field('Password'), 'Sample');
  const rules = screen.getByRole('list', { name: 'Password rules' });
  expect(rules).toHaveTextContent('An uppercase letter (done)');
  expect(rules).toHaveTextContent('A number (still needed)');
});
