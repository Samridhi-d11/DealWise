import { useState } from 'react';
import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { expect, test } from 'vitest';

// Test harness fixture only. No production page has been accepted yet.
function ExampleToggle() {
  const [saved, setSaved] = useState(false);
  return (
    <button aria-pressed={saved} onClick={() => setSaved(!saved)}>
      Save
    </button>
  );
}

test('DW-001 | React harness | keyboard activation changes the pressed state', async () => {
  const user = userEvent.setup();
  render(<ExampleToggle />);
  const action = screen.getByRole('button', { name: 'Save', pressed: false });
  await user.tab();
  expect(action).toHaveFocus();
  await user.keyboard('{Enter}');
  expect(action).toHaveAttribute('aria-pressed', 'true');
});
