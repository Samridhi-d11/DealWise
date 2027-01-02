const defaultOrigin = 'http://localhost:5091';
const localOrigin = /^https?:\/\/(?:localhost|127\.0\.0\.1|\[::1\])(?::[0-9]{1,5})?\/?$/i;

export function resolveApiOrigin(value = defaultOrigin): string {
  const candidate = value.trim();
  if (!localOrigin.test(candidate) || !URL.canParse(candidate) || new URL(candidate).port === '0') {
    throw new Error('DEALWISE_API_ORIGIN must be a local HTTP(S) origin with a valid port.');
  }

  return new URL(candidate).origin;
}
