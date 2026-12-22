import { screen } from '@testing-library/react';
import { expect, test } from 'vitest';
import { openPage } from '@/features/search/pages/searchTestKit';

test('Keyboard users can skip the menu, and a followed link moves focus to the new page', async () => {
  const { user } = openPage('/wishlist', () => []);
  await screen.findByRole('heading', { name: 'Wishlist' });
  await user.tab();
  expect(screen.getByRole('link', { name: 'Skip to content' })).toHaveFocus();
  await user.keyboard('{Enter}');
  expect(screen.getByRole('heading', { name: 'Wishlist' })).toHaveFocus();
  await user.click(screen.getByRole('link', { name: 'History' }));
  expect(await screen.findByRole('heading', { name: 'Search history' })).toHaveFocus();
});
