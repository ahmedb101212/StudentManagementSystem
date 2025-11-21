import { defineConfig } from '@playwright/test';

export default defineConfig({
    testDir: './tests',
    timeout: 30000,
    retries: 1,
    reporter: [
        ['line'],
        ['allure-playwright']
    ],
    use: {
        baseURL: 'http://localhost:5105', // ✅ Change to your frontend URL
        browserName: 'chromium',
        headless: true,
        screenshot: 'only-on-failure',
        ignoreHTTPSErrors: true,
        video: 'retain-on-failure'
    }
});