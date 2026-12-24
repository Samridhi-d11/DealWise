import { act, screen, waitFor } from '@testing-library/react';
import { expect, test, vi } from 'vitest';
import type { AxiosAdapter } from 'axios';
import { httpClient } from '@/shared/api/httpClient';
import { baseApi } from '@/shared/api/baseApi';
import { signedOut } from '@/features/authentication/sessionSlice';
import { profile, protectedApi, forget } from '@/features/authentication/api/session';
import { button, card, denied, find, home, office, openPage } from './addressTestKit';

async function deleting(name = 'Office') {
  const view = openPage([home, office]);
  await find(/^Studio/);
  await view.user.click(card(name).getByRole('button', { name: 'Delete' }));
  return view;
}
const primary = { ...office, isDefault: true };
const token = () => ({
  data: { accessToken: 'test.' + btoa(JSON.stringify({ sid: crypto.randomUUID() })) + '.test' },
});

test('DW-021-AC01 | Open addresses – Login shown without loading private data', async () => {
  const { api } = openPage([], 'signed-out');
  expect(await find('Welcome back')).toBeVisible();
  expect(api).not.toHaveBeenCalled();
});

test('DW-021-AC02 | Follow Manage addresses – Address list opens', async () => {
  const { user } = openPage([home], '/profile');
  await user.click(await find('Manage addresses'));
  expect(await screen.findByRole('heading', { name: 'Addresses' })).toBeVisible();
});

test('DW-021-AC03 | Load the list – Default appears first with badge', async () => {
  openPage([home, office]);
  await find(/^Studio/);
  expect(screen.getAllByRole('article')[0]).toHaveTextContent('Home');
  expect(card('Home').getByText('Default')).toBeVisible();
  expect(card('Office').queryByText('Default')).toBeNull();
});

test('DW-021-AC15 | Set as default – Refreshed list shows new default first', async () => {
  const { api, user } = openPage([home, office]);
  await find(/^Studio/);
  api
    .mockResolvedValueOnce({ status: 204 })
    .mockResolvedValue({ data: [primary, { ...home, isDefault: false }] });
  await user.click(button('Set as default'));
  await waitFor(() => expect(screen.getAllByRole('article')[0]).toHaveTextContent('Office'));
  expect(card('Office').getByText('Default')).toBeVisible();
  expect(api).toHaveBeenCalledWith(
    expect.objectContaining({ method: 'PATCH', url: 'addresses/' + office.publicId + '/default' }),
  );
});

test('DW-021-AC16 | Click Delete – Confirmation before request', async () => {
  const { api } = await deleting();
  expect(screen.getByRole('dialog', { name: 'Delete address?' })).toBeVisible();
  expect(api).toHaveBeenCalledTimes(1);
});

test('DW-021-AC17 | Cancel – Address retained', async () => {
  const { user, api } = await deleting();
  await user.click(button('Cancel'));
  expect(await find(/^Studio/)).toBeVisible();
  expect(api).toHaveBeenCalledTimes(1);
});

test('DW-021-AC18 | Confirm delete – Only selected card removed', async () => {
  const { user, api } = await deleting();
  api.mockResolvedValueOnce({ status: 204 }).mockResolvedValue({ data: [home] });
  await user.click(button('Delete address'));
  await waitFor(() => expect(screen.queryByText(/^Studio/)).not.toBeInTheDocument());
  expect(card('Home').getByText('Default')).toBeVisible();
  expect(api).toHaveBeenCalledWith(
    expect.objectContaining({ method: 'DELETE', url: 'addresses/' + office.publicId }),
  );
});

test('DW-021-AC19 | Select replacement and delete – Replacement required and submitted', async () => {
  const { user, api } = await deleting('Home');
  const confirm = button('Delete and set default');
  expect(confirm).toBeDisabled();
  await user.click(screen.getByRole('radio', { name: /Office/ }));
  api.mockResolvedValueOnce({ status: 204 }).mockResolvedValue({ data: [primary] });
  await user.click(confirm);
  await waitFor(() => expect(card('Office').getByText('Default')).toBeVisible());
  expect(api).toHaveBeenCalledWith(
    expect.objectContaining({
      method: 'DELETE',
      url: 'addresses/' + home.publicId,
      params: { replacementId: office.publicId },
    }),
  );
});

test('DW-021-AC20 | Check Delete – Disabled with explanation', async () => {
  openPage();
  await find(/^Fixture/);
  expect(button('Delete')).toBeDisabled();
  expect(await find(/before deleting this one/)).toBeVisible();
});

test('DW-021-AC24 | Retry – Addresses loaded', async () => {
  const { user } = openPage([home], '/addresses', { isAxiosError: true });
  await find(/Couldn’t refresh/);
  await user.click(button('Retry'));
  expect(await find(/^Fixture/)).toBeVisible();
});

test('DW-021-AC25 | Receive unauthorized response – Return to login', async () => {
  const { store } = openPage([], '/addresses', denied);
  expect(await find('Welcome back')).toBeVisible();
  expect(store.getState().session.profile).toBeNull();
});

test('DW-021-AC26 | Sign out – Cache and cards cleared', async () => {
  const { store } = openPage();
  await find(/^Fixture/);
  const queries = () => store.getState()[baseApi.reducerPath].queries;
  expect(Object.keys(queries())).toHaveLength(1);
  act(() => {
    store.dispatch(signedOut());
  });
  await find('Welcome back');
  expect(screen.queryByText(/^Fixture/)).toBeNull();
  expect(queries()).toEqual({});
});

test('DW-021-AC27 | Retry expired mutation – No write replay', async () => {
  forget();
  const post = vi
    .spyOn(httpClient, 'post')
    .mockResolvedValueOnce(token())
    .mockResolvedValueOnce(token());
  const adapter = vi
    .fn<AxiosAdapter>()
    .mockImplementation((config) =>
      Promise.reject(Object.assign(new Error('Expired'), denied, { config })),
    );
  const original = protectedApi.defaults.adapter;
  try {
    protectedApi.defaults.adapter = adapter;
    adapter.mockImplementationOnce((config) =>
      Promise.resolve({ config, data: {}, status: 200, statusText: 'OK', headers: {} }),
    );
    await profile();
    await expect(protectedApi.delete('addresses/' + home.publicId)).rejects.toMatchObject(denied);
    expect(post).toHaveBeenCalledTimes(2);
    expect(adapter).toHaveBeenCalledTimes(2);
  } finally {
    if (original) protectedApi.defaults.adapter = original;
    forget();
  }
});

test('DW-021-AC30 | Follow Back to profile – Profile opens', async () => {
  const { user } = openPage();
  await find(/^Fixture/);
  await user.click(screen.getByRole('link', { name: 'Back to profile' }));
  expect(await screen.findByRole('heading', { name: 'Profile' })).toBeVisible();
});
