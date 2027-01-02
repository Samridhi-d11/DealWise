import { act, screen, waitFor } from '@testing-library/react';
import { expect, test } from 'vitest';
import { button, conflict, drawer, field, fillOffice, find, home, office } from './addressTestKit';
function deferred<T>() {
  let resolve: (value: T) => void = () => {
    throw new Error('Promise not initialized');
  };
  const promise = new Promise<T>((done) => {
    resolve = done;
  });
  return { promise, resolve };
}
const pin = () => field('PIN code');
// The form fills these in just after the lookup message appears, so wait for the value.
const filled = (name: string, value: string) =>
  waitFor(() => expect(field(name)).toHaveValue(value));
const custom = () => screen.getByRole('radio', { name: 'Other' });
const suggestion = (postalCode: string, state: string) => ({
  data: { postalCode, state, district: 'Test District', suggestions: ['Sample'] },
});
async function rejectedEdit() {
  const view = await drawer(true);
  await view.user.type(field('Address line 1'), ' B');
  view.api.mockRejectedValueOnce(conflict);
  await view.user.click(button('Save address'));
  await find(/already saved/);
  return view;
}
test('DW-021-AC04 | Open Add – Blank fields and Home selected', async () => {
  await drawer();
  expect(field('Address line 1')).toHaveValue('');
  expect(screen.getByRole('radio', { name: 'Home' })).toBeChecked();
});

test('DW-021-AC05 | Select Other – Custom label appears', async () => {
  const { user } = await drawer();
  await user.click(custom());
  expect(field('Address label')).toHaveAttribute('maxlength', '50');
});

test('DW-021-AC06 | Switch to Home – Label hidden', async () => {
  const { user } = await drawer();
  await user.click(custom());
  await user.type(field('Address label'), 'PG');
  await user.click(screen.getByRole('radio', { name: 'Home' }));
  expect(screen.queryByLabelText(/Address label/)).not.toBeInTheDocument();
});

test('DW-021-AC07 | Submit invalid PIN – Validation blocks save and lookup', async () => {
  const { user, api, postal } = await drawer();
  await user.type(pin(), '012345');
  await user.click(button('Save address'));
  expect(await find('Enter a valid six-digit PIN code.')).toBeVisible();
  expect(field('Address line 1')).toBeInvalid();
  expect(api).toHaveBeenCalledTimes(1);
  expect(postal).not.toHaveBeenCalled();
});

test('DW-021-AC08 | Save – One new card and refreshed list', async () => {
  const { user, api } = await fillOffice();
  api.mockResolvedValueOnce({ data: office }).mockResolvedValue({ data: [home, office] });
  await user.click(button('Save address'));
  expect(await find(/^Studio/)).toBeVisible();
  expect(api.mock.calls[1]?.[0]).toMatchObject({
    method: 'POST',
    url: 'addresses',
    data: { addressType: 2, makeDefault: false, addressLine1: 'Studio', postalCode: '560001' },
  });
});

test('DW-021-AC09 | Save – Conflict shown and input retained', async () => {
  await rejectedEdit();
  expect(field('Address line 1')).toHaveValue('Fixture B');
});

test('DW-021-AC10 | Double click Save – Only one write sent', async () => {
  const { user, api } = await fillOffice();
  const pending = deferred<{ data: typeof office }>();
  api.mockReturnValueOnce(pending.promise);
  await user.dblClick(button('Save address'));
  expect(button('Saving…')).toBeDisabled();
  expect(api).toHaveBeenCalledTimes(2);
  pending.resolve({ data: office });
  expect(await find('Address added.')).toBeVisible();
});

test('DW-021-AC11 | Edit – Prefilled fields without PIN lookup', async () => {
  const { postal } = await drawer(true);
  expect(field('Address line 1')).toHaveValue(home.addressLine1);
  expect(pin()).toHaveValue(home.postalCode);
  expect(postal).not.toHaveBeenCalled();
});

test('DW-021-AC12 | Check Update – Button disabled', async () => {
  await drawer(true);
  expect(button('Save address')).toBeDisabled();
});

test('DW-021-AC13 | Cancel and discard – Original remains', async () => {
  const { user, api } = await drawer(true);
  await user.type(field('City'), ' B');
  await user.click(button('Cancel'));
  await user.click(button('Discard'));
  expect(await find(/Test City, Kerala/)).toBeVisible();
  expect(api).toHaveBeenCalledTimes(1);
});

test('DW-021-AC14 | Close and keep editing – Draft retained', async () => {
  const { user } = await drawer();
  await user.type(field('City'), 'Goa');
  await user.keyboard('{Escape}');
  await user.click(button('Keep editing'));
  expect(field('City')).toHaveValue('Goa');
});

test('DW-021-AC21 | Wait for lookup – State and district suggested', async () => {
  const { user, postal } = await drawer();
  postal.mockResolvedValueOnce(suggestion('560001', 'Karnataka'));
  await user.type(pin(), '560001');
  await find(/nearby post offices/);
  await filled('State', 'Karnataka');
  await filled('District', 'Test District');
});

test('DW-021-AC22 | Type state manually and retry – Manual correction preserved', async () => {
  const { user, postal } = await drawer();
  await user.type(pin(), '560001');
  await find(/Lookup unavailable/);
  await user.selectOptions(field('State'), 'Goa');
  postal.mockResolvedValueOnce(suggestion('560001', 'Karnataka'));
  await user.click(button('Retry'));
  await find(/nearby post offices/);
  await filled('District', 'Test District');
  expect(field('State')).toHaveValue('Goa');
});

test('DW-021-AC23 | Resolve older result last – Latest PIN wins', async () => {
  const { user, postal } = await drawer();
  const first = deferred<ReturnType<typeof suggestion>>();
  postal.mockReturnValueOnce(first.promise).mockResolvedValueOnce(suggestion('122001', 'Haryana'));
  await user.type(pin(), '560001');
  await waitFor(() => expect(postal).toHaveBeenCalledTimes(1), { timeout: 3000 });
  await user.clear(pin());
  await user.type(pin(), '122001');
  await find(/nearby post offices/);
  await filled('State', 'Haryana');
  await act(async () => {
    first.resolve(suggestion('560001', 'Karnataka'));
    await first.promise;
  });
  expect(field('State')).toHaveValue('Haryana');
});

test('Lookup spellings of a state still select it', async () => {
  const { user, postal } = await drawer();
  postal.mockResolvedValueOnce(suggestion('605001', 'Pondicherry'));
  await user.type(pin(), '605001');
  await find(/nearby post offices/);
  await filled('State', 'Puducherry');
});

test('DW-021-AC28 | Escape – Focus returns to opener', async () => {
  const { user } = await drawer();
  await user.keyboard('{Escape}');
  await waitFor(() => expect(button('Add address')).toHaveFocus());
});

test('DW-021-AC29 | Correct and save – Error clears and update succeeds', async () => {
  const { api, user } = await rejectedEdit();
  await user.type(field('Address line 1'), '2');
  expect(screen.queryByText(/already saved/)).not.toBeInTheDocument();
  const saved = { ...home, addressLine1: 'Fixture B2' };
  api.mockResolvedValueOnce({ data: saved }).mockResolvedValue({ data: [saved] });
  await user.click(button('Save address'));
  expect(await find(/^Fixture B2/)).toBeVisible();
  expect(api).toHaveBeenCalledWith(
    expect.objectContaining({ method: 'PUT', url: 'addresses/' + home.publicId }),
  );
});
