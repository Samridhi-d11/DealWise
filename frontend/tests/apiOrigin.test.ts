// @vitest-environment node
import { describe, expect, it } from 'vitest';
import { resolveApiOrigin } from '../config/apiOrigin';

describe('development API proxy', () => {
  it('uses the local API when no override exists', () => {
    expect(resolveApiOrigin()).toBe('http://localhost:5091');
  });

  it.each(['http://127.0.0.1:5092', 'https://localhost:7091', 'http://[::1]:5091'])(
    'normalizes %s for both routes',
    (origin) => {
      expect(resolveApiOrigin(origin + '/')).toBe(origin);
    },
  );

  it.each([
    '',
    'https://example.com',
    'http://localhost:65536',
    'http://localhost:0',
    'http://localhost/api',
    'http://localhost?token=example',
    'http://user:example@localhost',
    'file:///tmp',
  ])('rejects invalid origins without echoing input (case %#)', (origin) => {
    expect(() => resolveApiOrigin(origin)).toThrow(
      /^DEALWISE_API_ORIGIN must be a local HTTP\(S\) origin with a valid port\.$/,
    );
  });
});
