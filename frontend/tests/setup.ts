import '@testing-library/jest-dom/vitest';
import { cleanup, configure } from '@testing-library/react';
import { afterEach } from 'vitest';

// Pages load on demand, which can take over a second on a busy computer. The checks stay the same.
configure({ asyncUtilTimeout: 5000 });

afterEach(cleanup);
