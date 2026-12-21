import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { Provider } from 'react-redux';
import { MemoryRouter } from 'react-router-dom';
import { expect, test, vi } from 'vitest';
import { createAppStore } from '@/app/store/store';
import SessionRoutes from '@/features/authentication/SessionRoutes';
import * as session from '@/features/authentication/api/session';

const account = {
  fullName: 'Sample Shopper',
  email: 'shopper@example.invalid',
  mobile: '9000000000',
};
const button = (name: string) => screen.getByRole('button', { name });
const field = (label: string) => screen.getByLabelText(label);
const failure = (status: number) => ({ isAxiosError: true, response: { status } });
function openProfile(active = true) {
  const read = vi.spyOn(session, 'profile');
  if (active) read.mockResolvedValue(account);
  else read.mockRejectedValue(failure(401));
  const patch = vi.spyOn(session.protectedApi, 'patch').mockRejectedValue(failure(500));
  const post = vi.spyOn(session.protectedApi, 'post').mockRejectedValue(failure(422));
  const store = createAppStore();
  const user = userEvent.setup();
  render(
    <Provider store={store}>
      <MemoryRouter initialEntries={['/profile']}>
        <SessionRoutes />
      </MemoryRouter>
    </Provider>,
  );
  const click = async (name: string) => user.click(await screen.findByRole('button', { name }));
  async function fill(label: string, value: string) {
    await user.clear(field(label));
    await user.type(field(label), value);
  }
  return { user, click, fill, store, patch, post };
}
test('DW-020-AC01 | profile requires login', async () => {
  openProfile(false);
  expect(await screen.findByRole('heading', { name: 'Welcome back' })).toBeVisible();
  expect(screen.queryByText(account.email)).not.toBeInTheDocument();
});
test('DW-020-AC02 | unchanged details cannot be saved and cancel restores values', async () => {
  const { click, fill, patch } = openProfile();
  await click('Edit');
  expect(field('Email address')).toHaveAttribute('readonly');
  expect(button('Save changes')).toBeDisabled();
  await fill('Full name', 'Changed');
  await click('Cancel');
  await click('Edit');
  expect(field('Full name')).toHaveValue(account.fullName);
  expect(patch).not.toHaveBeenCalled();
});
test('DW-020-AC03 | invalid name and mobile block updates', async () => {
  const { click, fill, patch } = openProfile();
  await click('Edit');
  await fill('Full name', ' ');
  await fill('Mobile number', '123');
  await click('Save changes');
  expect(await screen.findByText('Enter your full name.')).toBeVisible();
  expect(field('Mobile number')).toBeInvalid();
  expect(patch).not.toHaveBeenCalled();
});
test('DW-020-AC04 | failed edits can be retried and home shows the saved name', async () => {
  const { click, fill, user, patch } = openProfile();
  await click('Edit');
  await fill('Full name', 'New Name');
  await click('Save changes');
  expect(await screen.findByText(/Could not save changes/)).toBeVisible();
  patch.mockResolvedValueOnce({ data: { ...account, fullName: 'New Name' } });
  await click('Save changes');
  expect(await screen.findByText('Profile updated.')).toBeVisible();
  expect(patch).toHaveBeenLastCalledWith('profile', { fullName: 'New Name' });
  await user.click(screen.getByRole('link', { name: 'Back to home' }));
  expect(await screen.findByText('Welcome, New Name')).toBeVisible();
});
const generate = () => crypto.randomUUID().slice(0, 6) + 'Ab1!';
test('DW-020-AC05 | reject reuse and mismatch then clear secrets on cancel', async () => {
  const { click, fill, post } = openProfile();
  const current = generate();
  await click('Change password');
  await fill('Current password', current);
  await fill('New password', current);
  await fill('Confirm new password', current + 'x');
  await click('Update password');
  expect(await screen.findByText('Choose a different password.')).toBeVisible();
  expect(screen.getByText('Passwords do not match.')).toBeVisible();
  expect(post).not.toHaveBeenCalled();
  await click('Cancel');
  await click('Change password');
  expect(field('Current password')).toHaveValue('');
  expect(field('New password')).toHaveAttribute('type', 'password');
});
test('DW-020-AC06 | retry wrong current password then return to login', async () => {
  const { click, fill, post, store } = openProfile();
  const currentPassword = generate();
  const newPassword = currentPassword + 'x';
  await click('Change password');
  await fill('Current password', currentPassword + 'y');
  await fill('New password', newPassword);
  await fill('Confirm new password', newPassword);
  await click('Update password');
  expect(await screen.findByText('Current password is incorrect.')).toBeVisible();
  expect(store.getState().session.profile).toEqual(account);
  await fill('Current password', currentPassword);
  post.mockResolvedValueOnce({ status: 204 });
  await click('Update password');
  expect(await screen.findByText(/Password updated/)).toBeVisible();
  expect(post).toHaveBeenLastCalledWith(
    'auth/change-password',
    { currentPassword, newPassword },
    { headers: { 'X-DealWise': '1' } },
  );
  expect(store.getState().session.profile).toBeNull();
});
