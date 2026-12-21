import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { AxiosError } from 'axios';
import { Provider } from 'react-redux';
import { MemoryRouter } from 'react-router-dom';
import { expect, test, vi } from 'vitest';
import { App } from '@/app/App';
import { createAppStore } from '@/app/store/store';
import { httpClient } from '@/shared/api/httpClient';

function renderRoute(path = '/system') {
  render(
    <Provider store={createAppStore()}>
      <MemoryRouter initialEntries={[path]}>
        <App />
      </MemoryRouter>
    </Provider>,
  );
}

const healthy = { data: { status: 'ok' }, status: 200 };

test('DW-004-AC01 | a successful check can be repeated', async () => {
  const request = vi.spyOn(httpClient, 'request').mockResolvedValue(healthy);
  const user = userEvent.setup();
  renderRoute();
  expect(await screen.findByText('API connected')).toBeVisible();
  expect(screen.getByRole('link', { name: 'Swagger UI' })).toHaveAttribute(
    'href',
    '/swagger/index.html',
  );
  await user.click(screen.getByRole('button', { name: 'Check again' }));
  expect(request).toHaveBeenCalledTimes(2);
  expect(request).toHaveBeenCalledWith(expect.objectContaining({ url: 'health' }));
});

test('DW-004-AC02 | network failure clears stale results and retry reconnects', async () => {
  vi.spyOn(httpClient, 'request')
    .mockResolvedValueOnce(healthy)
    .mockRejectedValueOnce(new AxiosError('untrusted message', 'ERR_NETWORK'))
    .mockResolvedValueOnce(healthy);
  const user = userEvent.setup();
  renderRoute();
  await user.click(await screen.findByRole('button', { name: 'Check again' }));
  expect(await screen.findByText('Connection failed')).toBeVisible();
  expect(screen.queryByText('{"status":"ok"}')).not.toBeInTheDocument();
  expect(screen.queryByText('untrusted message')).not.toBeInTheDocument();
  await user.click(screen.getByRole('button', { name: 'Retry connection' }));
  expect(await screen.findByText('API connected')).toBeVisible();
});

test('DW-004-AC03 | invalid response cannot signal success', async () => {
  vi.spyOn(httpClient, 'request').mockResolvedValue({ data: '<html>', status: 200 });
  renderRoute();
  expect(await screen.findByText('INVALID_RESPONSE')).toBeVisible();
});

test('DW-004-AC04 | unknown routes offer navigation home', async () => {
  renderRoute('/missing');
  expect(
    await screen.findByRole('link', { name: 'Return to connection overview' }),
  ).toHaveAttribute('href', '/system');
});
