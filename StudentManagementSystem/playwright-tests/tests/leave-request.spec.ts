import { test, expect } from '@playwright/test';

const baseUrl = 'http://localhost:5105';

test.describe('Leave Request CRUD', () => {
    test('should create a new leave request', async ({ page }) => {
        await page.goto(`${baseUrl}/LeaveRequests/Create`);

        await page.locator('input[name="StartDate"]').fill('2025-07-01');
        await page.locator('input[name="EndDate"]').fill('2025-07-05');
        await page.selectOption('select[name="LeaveType"]', { label: 'Sick Leave' });
        await page.locator('textarea[name="Reason"]').fill('Flu recovery');
        await page.selectOption('select[name="Status"]', { label: 'Pending' });
        await page.locator('input[name="AppliedOn"]').fill('2025-06-22');

        await page.click('button[type="submit"]'); // updated to target the real submit button

        await expect(page).toHaveURL(`${baseUrl}/LeaveRequests`);
        await expect(page.locator('body')).toContainText('Sick Leave');
    });

    test('should view details of the most recent leave request', async ({ page }) => {
        await page.goto(`${baseUrl}/LeaveRequests`);

        const detailsLink = page.locator('a[title="Details"]').last();
        await expect(detailsLink).toBeVisible({ timeout: 7000 });
        await detailsLink.click();

        await expect(page.getByRole('heading', { name: /Leave Request Details/i })).toBeVisible();

        // Fix strict mode violation by targeting exact indexes
        const ddElements = page.locator('dd');
        await expect(ddElements.nth(2)).toHaveText('Sick Leave'); // LeaveType
        await expect(ddElements.nth(3)).toHaveText('Flu recovery'); // Reason
    });


    test('should edit the most recent leave request', async ({ page }) => {
        await page.goto(`${baseUrl}/LeaveRequests`);

        const editLink = page.locator('a[title="Edit"]').last();
        await expect(editLink).toBeVisible({ timeout: 7000 });
        await editLink.click();

        await expect(page.getByRole('heading', { name: /edit leave request/i })).toBeVisible();

        await page.selectOption('select[name="LeaveType"]', { label: 'Casual Leave' });
        await page.fill('textarea[name="Reason"]', 'Updated reason via automated test');

        await page.click('button[type="submit"]');

        await expect(page).toHaveURL(/.*LeaveRequests/);
        await expect(page.locator('body')).toContainText('Casual Leave');
    });

    test('should delete the most recent leave request', async ({ page }) => {
        await page.goto(`${baseUrl}/LeaveRequests`);

        const deleteLink = page.locator('a[title="Delete"]').last();
        await expect(deleteLink).toBeVisible({ timeout: 7000 });
        await deleteLink.click();

        await expect(page.locator('h1')).toContainText('Delete Leave Request');
        await page.click('button:has-text("Confirm Delete")');

        await expect(page).toHaveURL(`${baseUrl}/LeaveRequests`);
        await expect(page.locator('body')).not.toContainText('Casual Leave');
    });
});
