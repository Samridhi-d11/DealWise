import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { Provider } from 'react-redux';
import { MemoryRouter } from 'react-router-dom';
import { expect, test, vi } from 'vitest';
import { createAppStore } from '@/app/store/store';
import SessionRoutes from '@/features/authentication/SessionRoutes';
import * as session from '@/features/authentication/api/session';
import type { Saved, Product } from '../api/cardsApi';

const debit = { issuerCode: 'SBI', productCode: 'GLOBAL' };
const credit = { issuerCode: 'ICICI', productCode: 'AMAZON' };
const products: Product[] = [
  { ...debit, issuer: 'State Bank', type: 'Debit', name: 'Global' },
  { ...credit, issuer: 'ICICI Bank', type: 'Credit', name: 'Amazon Pay' },
];
const selection = { ...debit, networkCode: 'VISA', nickname: 'Travel' };
const card = { ...selection, publicId: crypto.randomUUID() };
const response = (saved: Saved[]) => ({ data: { products, saved }, status: 200 });
const empty = { data: '', status: 204 };
const failure = (status: number) => ({ isAxiosError: true, response: { status } });
const button = (name: string) => screen.getByRole('button', { name });
const find = (text: string) => screen.findByText(text, {}, { timeout: 4000 });
const nickname = () => screen.getByPlaceholderText('e.g. Everyday');

function open(rows: Saved[] = [], mode = 'cards') {
  const user = userEvent.setup();
  const profile = vi.spyOn(session, 'profile');
  if (mode === 'guest') profile.mockRejectedValue(failure(401));
  else
    profile.mockResolvedValue({
      fullName: 'Test Shopper',
      email: 'test@example.invalid',
      mobile: '9000000000',
    });
  const api = vi.spyOn(session.protectedApi, 'request').mockResolvedValue(response(rows));
  if (mode === 'offline') api.mockRejectedValueOnce(failure(503));
  render(
    <Provider store={createAppStore()}>
      <MemoryRouter initialEntries={[mode === 'profile' ? '/profile' : '/cards']}>
        <SessionRoutes />
      </MemoryRouter>
    </Provider>,
  );
  return { api, user };
}
async function drawer(edit = false) {
  const view = open(edit ? [card] : []);
  await find(edit ? 'Travel' : 'No saved cards yet');
  await view.user.click(button(edit ? 'Edit' : 'Add card'));
  return view;
}

test('DW-023-AC01 | Guests cannot read saved cards', async () => {
  const { api } = open([], 'guest');
  expect(await find('Welcome back')).toBeVisible();
  expect(api).not.toHaveBeenCalled();
});
test('DW-023-AC02 | Profile opens multiple saved cards and returns to profile', async () => {
  const { user } = open(
    [card, { ...credit, publicId: crypto.randomUUID(), nickname: null, networkCode: null }],
    'profile',
  );
  await user.click(await find('Manage cards'));
  expect(await find('Debit · Visa')).toBeVisible();
  expect(screen.getByText('Credit')).toBeVisible();
  await user.click(await find('Back to profile'));
  expect(await find('Manage cards')).toBeVisible();
});
test('DW-023-AC03 | Retry after failure restores empty state', async () => {
  const { user, api } = open([], 'offline');
  await find('Retry');
  expect(button('Add card')).toBeDisabled();
  await user.click(button('Retry'));
  expect(await find('No saved cards yet')).toBeVisible();
  expect(api).toHaveBeenCalledTimes(2);
});
test('DW-023-AC04 | Search and filter only matching products', async () => {
  const { user } = await drawer();
  expect(button('Save card')).toBeDisabled();
  await user.click(button('Credit'));
  await user.type(screen.getByRole('searchbox'), 'state');
  expect(screen.getByText(/No matching cards/)).toBeVisible();
  await user.click(button('Debit'));
  await user.click(screen.getByRole('radio', { name: /Global/ }));
  expect(screen.queryByText(/Network/)).not.toBeInTheDocument();
  await user.clear(screen.getByRole('searchbox'));
  await user.type(screen.getByRole('searchbox'), 'state glob');
  expect(screen.getByRole('radio', { name: /Global/ })).toBeVisible();
  await user.selectOptions(screen.getByRole('combobox', { name: 'Bank' }), 'ICICI Bank');
  expect(screen.getByText(/No matching cards/)).toBeVisible();
  await user.keyboard('{Escape}');
  expect(screen.queryByRole('dialog')).not.toBeInTheDocument();
});
test('DW-023-AC05 | Save by catalog reference and reload the list', async () => {
  const { user, api } = await drawer();
  await user.click(screen.getByRole('radio', { name: /Global/ }));
  await user.type(nickname(), ' Travel ');
  api.mockResolvedValueOnce(empty).mockResolvedValue(response([card]));
  await user.click(button('Save card'));
  expect(await find('Travel')).toBeVisible();
  expect(api.mock.calls[1]?.[0]).toMatchObject({ url: 'cards', method: 'POST' });
  expect(api.mock.calls[1]?.[0].data).toEqual({ ...selection, networkCode: null });
  expect(api).toHaveBeenCalledTimes(3);
});
test('DW-023-AC06 | Editing to a different product clears the old network', async () => {
  const { user, api } = await drawer(true);
  await user.type(screen.getByRole('searchbox'), 'amazon');
  await user.click(screen.getByRole('radio'));
  await user.clear(nickname());
  const data = { ...credit, networkCode: null, nickname: null };
  api
    .mockResolvedValueOnce(empty)
    .mockResolvedValue(response([{ ...data, publicId: card.publicId }]));
  await user.click(button('Save card'));
  expect(await find('Amazon Pay')).toBeVisible();
  expect(api.mock.calls[1]?.[0]).toMatchObject({
    url: 'cards/' + card.publicId,
    method: 'PUT',
    data,
  });
});
test('Editing the nickname keeps a network saved earlier', async () => {
  const { user, api } = await drawer(true);
  await user.clear(nickname());
  await user.type(nickname(), 'Daily');
  api.mockResolvedValueOnce(empty);
  await user.click(button('Save card'));
  await waitFor(() =>
    expect(api.mock.calls[1]?.[0].data).toEqual({ ...selection, nickname: 'Daily' }),
  );
});
test('DW-023-AC07 | Numeric nicknames are blocked and duplicates preserve the form', async () => {
  const { user, api } = await drawer();
  await user.click(screen.getByRole('radio', { name: /Global/ }));
  await user.type(nickname(), '1234');
  await user.click(button('Save card'));
  expect(await find('Use letters and spaces, without numbers.')).toBeVisible();
  expect(api).toHaveBeenCalledTimes(1);
  await user.clear(nickname());
  await user.type(nickname(), 'Daily');
  api.mockRejectedValueOnce(failure(409));
  await user.click(button('Save card'));
  expect(await find('You already saved this card.')).toBeVisible();
  expect(nickname()).toHaveValue('Daily');
});
test('DW-023-AC08 | Cancel preserves the card and confirmation removes only the selected ID', async () => {
  const { user, api } = open([card]);
  await find('Travel');
  await user.click(button('Remove'));
  await user.click(button('Cancel'));
  expect(api).toHaveBeenCalledTimes(1);
  await user.click(button('Remove'));
  api.mockResolvedValueOnce(empty).mockResolvedValue(response([]));
  await user.click(button('Remove card'));
  expect(await find('No saved cards yet')).toBeVisible();
  expect(api.mock.calls[1]?.[0]).toMatchObject({ url: 'cards/' + card.publicId, method: 'DELETE' });
});
test('DW-023-AC09 | Repeated clicks cannot send a second save', async () => {
  const { user, api } = await drawer();
  await user.click(screen.getByRole('radio', { name: /Amazon/ }));
  let finish: () => void = () => {
    throw new Error('Request not started');
  };
  api.mockImplementationOnce(
    () =>
      new Promise((resolve) => {
        finish = () => {
          resolve(empty);
        };
      }),
  );
  await user.click(button('Save card'));
  expect(button('Saving…')).toBeDisabled();
  expect(api).toHaveBeenCalledTimes(2);
  finish();
  await waitFor(() => expect(screen.queryByRole('dialog')).not.toBeInTheDocument());
});
