import { render, screen, within } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { Provider } from 'react-redux';
import { MemoryRouter } from 'react-router-dom';
import { vi } from 'vitest';
import { createAppStore } from '@/app/store/store';
import SessionRoutes from '@/features/authentication/SessionRoutes';
import * as session from '@/features/authentication/api/session';
import { httpClient } from '@/shared/api/httpClient';
import type { Address } from '../types/address';

export const home: Address = {
  publicId: crypto.randomUUID(),
  addressType: 1,
  customLabel: null,
  addressLine1: 'Fixture',
  addressLine2: null,
  addressLine3: null,
  addressLine4: null,
  city: 'Test City',
  state: 'Kerala',
  district: null,
  postalCode: '560001',
  isDefault: true,
};
export const office: Address = {
  ...home,
  publicId: crypto.randomUUID(),
  addressType: 2,
  addressLine1: 'Studio',
  isDefault: false,
};
export const denied = { isAxiosError: true, response: { status: 401 } };
export const conflict = {
  isAxiosError: true,
  response: { status: 409, data: { code: 'DUPLICATE_ADDRESS' } },
};
export const button = (name: string) => screen.getByRole('button', { name });
export const field = (name: string) => screen.getByLabelText(name, { exact: false });
export function card(name: string) {
  const item = screen.getByRole('heading', { name }).closest('article');
  if (!item) throw new Error('Missing address card');
  return within(item);
}
export const find = (text: string | RegExp) => screen.findByText(text, {}, { timeout: 3500 });

export function openPage(rows: Address[] = [home], path = '/addresses', failure?: unknown) {
  const user = userEvent.setup();
  const profile = vi.spyOn(session, 'profile');
  if (path === 'signed-out') profile.mockRejectedValue(denied);
  else
    profile.mockResolvedValue({
      fullName: 'Sample Shopper',
      email: 'sample@example.invalid',
      mobile: '9000000000',
    });
  const api = vi
    .spyOn(session.protectedApi, 'request')
    .mockResolvedValue({ data: rows, status: 200 });
  if (failure) api.mockRejectedValueOnce(failure);
  const postal = vi.spyOn(httpClient, 'get').mockRejectedValue(new Error('offline'));
  const store = createAppStore();
  render(
    <Provider store={store}>
      <MemoryRouter initialEntries={[path === 'signed-out' ? '/addresses' : path]}>
        <SessionRoutes />
      </MemoryRouter>
    </Provider>,
  );
  return { api, postal, user, store };
}
export async function drawer(edit = false) {
  const view = openPage();
  await find(/^Fixture/);
  await view.user.click(button(edit ? 'Edit' : 'Add address'));
  return view;
}
export async function fillOffice() {
  const view = await drawer();
  const { user } = view;
  await user.click(screen.getByRole('radio', { name: 'Office' }));
  for (const [label, value] of [
    ['Address line 1', 'Studio'],
    ['City', 'Test City'],
    ['PIN code', '560001'],
  ] as const) {
    await user.click(field(label));
    await user.paste(value);
  }
  await user.selectOptions(field('State'), 'Kerala');
  return view;
}
