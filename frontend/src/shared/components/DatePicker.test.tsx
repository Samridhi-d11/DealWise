import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { useState } from 'react';
import { expect, test } from 'vitest';
import { addMonths, monthGrid } from '@/shared/utils/calendar';
import { DatePicker } from './DatePicker';

function Form({ start }: { start: string }) {
  const [value, change] = useState(start);
  return (
    <>
      <DatePicker label="Expiry" value={value} change={change} />
      <output>{value}</output>
    </>
  );
}
const field = () => screen.getByRole('button', { name: /^Expiry/ });
const chosen = () => screen.getByRole('status');

test('Picks a day with the month, year and arrow keys', async () => {
  const user = userEvent.setup();
  render(<Form start="2027-01-31" />);
  await user.click(field());
  await user.click(screen.getByRole('button', { name: 'Next month' }));
  await user.selectOptions(screen.getByRole('combobox', { name: 'Year' }), '2028');
  await user.click(screen.getByRole('button', { name: '28 Feb 2028' }));
  expect(chosen()).toHaveTextContent('2028-02-28');
  expect(field()).toHaveFocus();
  await user.click(field());
  await user.keyboard('{ArrowRight}{ArrowRight}{Enter}');
  expect(chosen()).toHaveTextContent('2028-03-01');
});
test('Escape closes the calendar and Clear empties the date', async () => {
  const user = userEvent.setup();
  render(<Form start="2027-01-31" />);
  await user.click(field());
  await user.keyboard('{Escape}');
  expect(screen.queryByRole('combobox')).not.toBeInTheDocument();
  await user.click(screen.getByRole('button', { name: 'Clear date' }));
  expect(chosen()).toBeEmptyDOMElement();
});
test('Months keep to their last day and start on Monday', () => {
  expect(addMonths('2027-01-31', 1)).toBe('2027-02-28');
  expect(addMonths('2028-03-31', -1)).toBe('2028-02-29');
  expect(monthGrid('2027-01-15')[0]).toBe('2026-12-28');
  expect(monthGrid('2027-01-15')).toHaveLength(35);
  expect(monthGrid('2027-05-15')).toHaveLength(42);
});
