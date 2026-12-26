import type { UnknownAction } from '@reduxjs/toolkit';
import type { AxiosInstance } from 'axios';

// What signed-in requests need from the login feature. The app store supplies it, so shared code
// never imports a business feature.
export interface SessionAccess {
  loadClient: () => Promise<AxiosInstance>;
  expired: () => UnknownAction;
}

function isSessionAccess(extra: unknown): extra is SessionAccess {
  return !!extra && typeof extra === 'object' && 'loadClient' in extra && 'expired' in extra;
}

export function sessionAccessFrom(extra: unknown): SessionAccess {
  if (!isSessionAccess(extra)) throw new Error('The store was created without session access');
  return extra;
}
