import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { Provider } from 'react-redux';
import { MemoryRouter } from 'react-router-dom';
import { expect, test, vi } from 'vitest';
import { createAppStore } from '@/app/store/store';
import SessionRoutes from '@/features/authentication/SessionRoutes';
import * as session from '@/features/authentication/api/session';
import type { Membership } from '../api/membershipsApi';

const prime: Membership = {
  merchant: 'Amazon',
  merchantCode: 'AMAZON',
  plan: 'Prime',
  planCode: 'PRIME',
  saved: false,
  active: false,
  available: true,
  expiresOn: null,
};
const plus = {
  ...prime,
  merchant: 'Flipkart',
  merchantCode: 'FLIPKART',
  plan: 'Plus',
  planCode: 'PLUS',
};
const active = { ...prime, saved: true, active: true };
const expired = { ...active, active: false, expiresOn: '2020-01-01' };
const path = 'memberships/AMAZON/PRIME';
const ok = { data: '', status: 204 };
const failed = (status: number) => ({ isAxiosError: true, response: { status } });
const button = (name: string | RegExp) => screen.getByRole('button', { name });
const find = (text: string) => screen.findByText(text, {}, { timeout: 4000 });
const response = (...data: Membership[]) => ({ status: 200, data });
function open(rows: Membership[], mode = 'member') {
  const profile = vi.spyOn(session, 'profile');
  if (mode === 'guest') profile.mockRejectedValue(failed(401));
  else
    profile.mockResolvedValue({
      fullName: 'Test Shopper',
      email: 'test@example.invalid',
      mobile: '9000000000',
    });
  const api = vi.spyOn(session.protectedApi, 'request').mockResolvedValue(response(...rows));
  if (mode === 'offline') api.mockRejectedValueOnce(failed(503));
  const user = userEvent.setup();
  render(
    <Provider store={createAppStore()}>
      <MemoryRouter initialEntries={[mode === 'profile' ? '/profile' : '/memberships']}>
        <SessionRoutes />
      </MemoryRouter>
    </Provider>,
  );
  return { user, api };
}
async function add() {
  const view = open([prime, plus]);
  await find('No saved memberships yet');
  await view.user.click(button('Add membership'));
  return view;
}
test('DW-024-AC01 | Guest sees login without private requests', async () => {
  const { api } = open([], 'guest');
  expect(await find('Welcome back')).toBeVisible();
  expect(api).not.toHaveBeenCalled();
});
test('DW-024-AC02 | Manage memberships displays the account plans and returns to profile', async () => {
  const { user } = open([active, { ...plus, saved: true, expiresOn: '2020-01-01' }], 'profile');
  await user.click(await find('Manage memberships'));
  expect(await find('Active')).toBeVisible();
  expect(await find('Expired')).toBeVisible();
  await user.click(await find('Back to profile'));
  expect(await find('Manage memberships')).toBeVisible();
});
test('DW-024-AC03 | Retry restores the empty list', async () => {
  const { user } = open([prime], 'offline');
  await find('Retry');
  expect(button('Add membership')).toBeDisabled();
  await user.click(button('Retry'));
  expect(await find('No saved memberships yet')).toBeVisible();
});
test('DW-024-AC04 | Search by store and plan resets stale selections', async () => {
  const { user } = await add();
  const search = screen.getByRole('searchbox');
  await user.type(search, 'amazon');
  await user.click(screen.getByRole('radio'));
  await user.type(search, 'x');
  expect(screen.getByText(/No matching plans/)).toBeVisible();
  expect(button('Save membership')).toBeDisabled();
  await user.clear(search);
  await user.type(search, 'plus');
  expect(screen.getByRole('radio', { name: /Flipkart/ })).toBeVisible();
  await user.keyboard('{Escape}');
  expect(screen.queryByRole('dialog')).not.toBeInTheDocument();
});
test('DW-024-AC05 | Save without expiry and hide saved choices', async () => {
  const { user, api } = await add();
  await user.click(screen.getByRole('radio', { name: /Prime/ }));
  api.mockResolvedValueOnce(ok).mockResolvedValue(response(active, plus));
  await user.click(button('Save membership'));
  expect(await find('No expiry date set')).toBeVisible();
  expect(api.mock.calls[1]?.[0]).toMatchObject({
    method: 'POST',
    url: 'memberships',
    data: { merchantCode: 'AMAZON', planCode: 'PRIME', expiresOn: null },
  });
  await user.click(button('Add membership'));
  expect(screen.queryByRole('radio', { name: /Prime/ })).not.toBeInTheDocument();
});
test('DW-024-AC06 | Edit date then renew without an expiry', async () => {
  const { user, api } = open([active]);
  await find('Active');
  await user.click(button('Edit'));
  await user.click(button(/^Expiry date/));
  await user.click(button('Next month'));
  const day = screen.getAllByRole('button', { name: /^15 / })[0] ?? expect.fail('Missing day');
  const chosen = day.getAttribute('aria-label');
  await user.click(day);
  expect(button(/^Expiry date/)).toHaveTextContent(chosen ?? '');
  api.mockResolvedValueOnce(ok).mockResolvedValue(response(expired));
  await user.click(button('Save membership'));
  expect(await find('Expired')).toBeVisible();
  expect(api.mock.calls[1]?.[0]).toMatchObject({
    method: 'PUT',
    url: path,
    data: { expiresOn: expect.stringMatching(/^\d{4}-\d{2}-15$/) as string },
  });
  await user.click(button('Renew'));
  expect(button(/^Expiry date/)).toHaveTextContent('Pick a date');
  api.mockResolvedValueOnce(ok).mockResolvedValue(response(active));
  await user.click(button('Save membership'));
  expect(await find('Active')).toBeVisible();
  expect(api.mock.calls[3]?.[0]).toMatchObject({
    method: 'PUT',
    url: path,
    data: { expiresOn: null },
  });
});
test('DW-024-AC07 | Conflict keeps the form open', async () => {
  const { user, api } = await add();
  await user.click(screen.getByRole('radio', { name: /Prime/ }));
  api.mockRejectedValueOnce(failed(409));
  await user.click(button('Save membership'));
  expect(await screen.findByRole('alert')).toHaveTextContent(/Already saved/);
  expect(screen.getByRole('radio', { name: /Prime/ })).toBeChecked();
});
test('DW-024-AC08 | Retired plans can only be removed with confirmation', async () => {
  const { user, api } = open([{ ...expired, available: false }]);
  await find('Unavailable');
  expect(button('Add membership')).toBeDisabled();
  expect(screen.queryByRole('button', { name: /Renew|Edit/ })).not.toBeInTheDocument();
  await user.click(button('Remove'));
  await user.click(button('Cancel'));
  expect(api).toHaveBeenCalledTimes(1);
  await user.click(button('Remove'));
  api.mockResolvedValueOnce(ok).mockResolvedValue(response(plus));
  await user.click(button('Remove membership'));
  expect(await find('No saved memberships yet')).toBeVisible();
  expect(api.mock.calls[1]?.[0]).toMatchObject({ url: path, method: 'DELETE' });
});
