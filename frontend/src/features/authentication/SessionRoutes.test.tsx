import { act, render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import axios, { type AxiosAdapter } from 'axios';
import { Provider } from 'react-redux';
import { MemoryRouter, useLocation } from 'react-router-dom';
import { beforeAll, beforeEach, expect, test, vi } from 'vitest';
import { App } from '@/app/App';
import { createAppStore } from '@/app/store/store';
import { sessionExpired } from './sessionSlice';
import { httpClient } from '@/shared/api/httpClient';

const userInfo = { fullName: 'Sample Shopper', email: 'shopper@example.invalid' };
const homeData: Record<string, unknown> = {
  cards: { products: [], saved: [] },
  memberships: [],
  lists: [],
  wishlist: [],
  history: [],
};
const denied = { isAxiosError: true, response: { status: 401 } };
const adapter = vi.fn<AxiosAdapter>();
const header = { headers: { 'X-DealWise': '1' } };
const button = (name: string) => screen.getByRole('button', { name });
const input = (name: string) => screen.getByLabelText(name);
const welcome = () => screen.findByRole('heading', { name: 'Welcome back' }, { timeout: 3500 });
const home = () =>
  screen.findByRole('heading', { name: 'Welcome, Sample Shopper' }, { timeout: 3500 });
const issue = () => ({ data: { accessToken: crypto.randomUUID() } });
type AxiosPost = typeof httpClient.post;

beforeAll(async () => {
  const api = axios.create({ adapter });
  vi.spyOn(axios, 'create').mockReturnValueOnce(api);
  await import('./api/session');
});

beforeEach(async () => {
  const { forget } = await import('./api/session');
  forget();
  adapter.mockReset().mockImplementation((config) =>
    Promise.resolve({
      config,
      data: homeData[config.url ?? ''] ?? userInfo,
      status: 200,
      statusText: 'OK',
      headers: {},
    }),
  );
});

function Path() {
  return <span data-testid="current-path">{useLocation().pathname}</span>;
}

function open(path = '/login', active = false, answers: ReturnType<AxiosPost>[] = []) {
  const user = userEvent.setup();
  const post = vi.spyOn(httpClient, 'post').mockRejectedValue(denied);
  if (active) post.mockResolvedValueOnce(issue());
  // Queued before rendering, because the page asks for a token as soon as it mounts.
  for (const answer of answers) post.mockReturnValueOnce(answer);
  const store = createAppStore();
  render(
    <Provider store={store}>
      <MemoryRouter initialEntries={[path]}>
        <App />
        <Path />
      </MemoryRouter>
    </Provider>,
  );
  return { user, post, store };
}

async function fillLogin() {
  const ui = open();
  await welcome();
  await ui.user.type(input('Email address'), userInfo.email);
  await ui.user.type(input('Password'), crypto.randomUUID());
  return ui;
}

test('DW-019-AC01 | a signed-out visit to home checks once and redirects to login', async () => {
  const { post } = open('/home');
  await welcome();
  expect(screen.getByTestId('current-path')).toHaveTextContent('/login');
  expect(post).toHaveBeenCalledExactlyOnceWith('auth/refresh', undefined, header);
  expect(adapter).not.toHaveBeenCalled();
});

test('DW-019-AC02 | invalid details stay on login and password visibility is reversible', async () => {
  const { user, post } = open();
  await welcome();
  await user.click(button('Log in'));
  expect(await screen.findByText('Enter your email address.')).toBeVisible();
  expect(input('Password')).toBeInvalid();
  await user.type(input('Email address'), 'invalid');
  await user.click(button('Log in'));
  expect(await screen.findByText('Enter a valid email address.')).toBeVisible();
  await user.click(button('Show password'));
  expect(input('Password')).toHaveAttribute('type', 'text');
  await user.click(button('Hide password'));
  expect(input('Password')).toHaveAttribute('type', 'password');
  expect(post).toHaveBeenCalledTimes(1);
});

test('DW-019-AC03 | rejected credentials allow retry with Remember me', async () => {
  const { user, post, store } = await fillLogin();
  expect(input('Remember me')).not.toBeChecked();
  await user.click(button('Log in'));
  expect(await screen.findByRole('alert')).toHaveTextContent(
    'Invalid email or password. After five failed attempts, wait 15 minutes',
  );
  expect(store.getState().session.profile).toBeNull();
  await user.click(input('Remember me'));
  post.mockResolvedValueOnce(issue());
  await user.click(button('Log in'));
  await home();
  expect(post).toHaveBeenLastCalledWith(
    'auth/login',
    expect.objectContaining({ email: userInfo.email, rememberMe: true }),
    header,
  );
  expect(screen.getByTestId('current-path')).toHaveTextContent('/home');
  expect(store.getState().session.profile).toEqual(userInfo);
  expect(screen.getByText(/logged in as/)).toHaveTextContent(userInfo.email);
});

test('DW-019-AC04 | a returning shopper restores the session before loading home', async () => {
  const { post } = open('/', true);
  await home();
  expect(post).toHaveBeenCalledExactlyOnceWith('auth/refresh', undefined, header);
  const config = adapter.mock.calls[0]?.[0];
  expect(config?.url).toBe('auth/me');
  expect(config?.headers.get('Authorization')).toMatch(/^Bearer .+/);
  expect(screen.getByTestId('current-path')).toHaveTextContent('/home');
});

test('DW-019-AC05 | logout clears the user and returns to login', async () => {
  const { user, post, store } = open('/home', true);
  await home();
  post.mockResolvedValueOnce({ status: 204 });
  await user.click(button('Log out'));
  await welcome();
  expect(post).toHaveBeenLastCalledWith('auth/logout', null, header);
  expect(store.getState().session.profile).toBeNull();
  expect(screen.getByTestId('current-path')).toHaveTextContent('/login');
  expect(screen.queryByText(/Sample Shopper/)).not.toBeInTheDocument();
});

test('DW-019-AC06 | failed logout displays retry feedback and preserves the session', async () => {
  const { user, post, store } = open('/home', true);
  await home();
  post.mockRejectedValueOnce(new Error('offline'));
  await user.click(button('Log out'));
  expect(await screen.findByRole('alert')).toHaveTextContent('Couldn’t log out.');
  expect(store.getState().session.profile).toEqual(userInfo);
  post.mockResolvedValueOnce({ status: 204 });
  await user.click(button('Log out'));
  await welcome();
});

test('DW-019-AC07 | an expired access token triggers one refresh and one retry', async () => {
  adapter.mockImplementationOnce((config) =>
    Promise.reject(Object.assign(new Error('Unauthorized'), denied, { config })),
  );
  const { post } = open('/home', true);
  post.mockResolvedValueOnce(issue());
  await home();
  // Home also loads its own tiles, so count only the profile request that was refused.
  expect(adapter.mock.calls.filter(([config]) => config.url === 'auth/me')).toHaveLength(2);
  expect(post).toHaveBeenCalledTimes(2);
  const first = adapter.mock.calls[0]?.[0].headers.get('Authorization');
  const second = adapter.mock.calls[1]?.[0].headers.get('Authorization');
  expect(first === second).toBe(false);
});

test('DW-019-AC08 | rejected renewal returns to login without a retry loop', async () => {
  adapter.mockImplementationOnce((config) =>
    Promise.reject(Object.assign(new Error('Unauthorized'), denied, { config })),
  );
  const { post } = open('/home', true);
  await welcome();
  expect(post).toHaveBeenCalledTimes(2);
  expect(adapter).toHaveBeenCalledTimes(1);
});

test('DW-019-AC09 | signup and login link to each other', async () => {
  const { user } = open();
  await welcome();
  await user.click(screen.getByRole('link', { name: 'Sign up' }));
  expect(
    await screen.findByRole('heading', { name: 'Create your account' }, { timeout: 3500 }),
  ).toBeVisible();
  await user.click(screen.getByRole('link', { name: 'Log in' }));
  await welcome();
});

test('DW-019-AC10 | another tab logging out clears the welcome page', async () => {
  const { store } = open('/home', true);
  await home();
  const channel = new BroadcastChannel('dealwise-auth');
  try {
    channel.postMessage('logout');
    await waitFor(() => expect(store.getState().session.profile).toBeNull());
    await welcome();
  } finally {
    channel.close();
  }
});

test('Logging in returns to the page a signed-out visitor asked for', async () => {
  const { user, post } = open('/cards');
  await welcome();
  post.mockResolvedValueOnce(issue());
  await user.type(input('Email address'), userInfo.email);
  await user.type(input('Password'), crypto.randomUUID());
  await user.click(button('Log in'));
  await waitFor(() => expect(screen.getByTestId('current-path')).toHaveTextContent('/cards'));
});

test('A session that ends by itself is explained and returns to the same page', async () => {
  const { user, post, store } = open('/login', true);
  await home();
  act(() => void store.dispatch(sessionExpired()));
  expect(await screen.findByText(/Your session ended/)).toBeVisible();
  post.mockResolvedValueOnce(issue());
  await user.type(input('Email address'), userInfo.email);
  await user.type(input('Password'), crypto.randomUUID());
  await user.click(button('Log in'));
  await waitFor(() => expect(screen.getByTestId('current-path')).toHaveTextContent('/home'));
});

// Home sends several requests together, so they are all refused when the access token expires.
test('DW-019-AC07 | requests refused together share one refresh and stay signed in', async () => {
  const token = (version: number) =>
    `header.${btoa(JSON.stringify({ sid: 'one-session', version }))}.signature`;
  const answer = adapter.getMockImplementation();
  adapter.mockImplementation((config) =>
    config.url !== 'auth/me' && config.headers.get('Authorization') === 'Bearer ' + token(1)
      ? Promise.reject(Object.assign(new Error('Unauthorized'), denied, { config }))
      : answer!(config),
  );
  let finishRefresh = () => {};
  const renewal = new Promise<{ data: { accessToken: string } }>((resolve) => {
    finishRefresh = () => resolve({ data: { accessToken: token(2) } });
  });
  const first = Promise.resolve({ data: { accessToken: token(1) } });
  const { post, store } = open('/home', false, [first, renewal]);
  await home();
  await waitFor(() => expect(post).toHaveBeenCalledTimes(2));
  // A request that starts while the token is being renewed waits for the new one.
  const { protectedApi } = await import('./api/session');
  const late = protectedApi.get('cards');
  await act(async () => {
    await new Promise((resolve) => setTimeout(resolve, 50));
    finishRefresh();
  });
  await expect(late).resolves.toMatchObject({ status: 200 });
  const renewed = () =>
    adapter.mock.calls
      .filter(([config]) => config.headers.get('Authorization') === 'Bearer ' + token(2))
      .map(([config]) => config.url);
  await waitFor(() =>
    expect(renewed()).toEqual(expect.arrayContaining(['memberships', 'lists', 'wishlist'])),
  );
  expect(post).toHaveBeenCalledTimes(2);
  expect(store.getState().session.profile).toEqual(userInfo);
  expect(screen.getByTestId('current-path')).toHaveTextContent('/home');
});
