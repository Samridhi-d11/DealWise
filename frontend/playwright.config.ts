import { defineConfig, devices } from '@playwright/test';

const browser = process.env.E2E_BROWSER;

// Started by scripts/test-e2e.sh, which provides the API and a throwaway database.
export default defineConfig({
  testDir: './e2e',
  outputDir: '../.local/e2e-results',
  forbidOnly: true,
  workers: 1,
  timeout: 60_000,
  expect: { timeout: 10_000 },
  reporter: 'list',
  use: {
    ...devices['Desktop Chrome'],
    baseURL: 'http://localhost:5173',
    trace: 'retain-on-failure',
    // An installed Chrome or Chromium can replace the one Playwright downloads.
    ...(browser && { launchOptions: { executablePath: browser } }),
  },
  webServer: { command: 'npm run dev', url: 'http://localhost:5173' },
});
