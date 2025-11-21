import { test, expect } from '@playwright/test';

const baseUrl = 'http://localhost:5105'; // Update if needed
const testStatus = `Test-${Date.now()}`;
const updatedStatus = `${testStatus}-Updated`;

test.describe('Attendance CRUD', () => {

    test('should create a new attendance record', async ({ page }) => {
        await page.goto(`${baseUrl}/Attendances/Create`);

        await page.locator('input[name="AttendanceDate"]').fill('2025-07-01');
        await page.locator('input[name="InTime"]').fill('08:00');
        await page.locator('input[name="OutTime"]').fill('16:00');
        await page.locator('input[name="Status"]').fill(testStatus);

        await page.getByRole('button', { name: /submit/i }).click();

        await expect(page).toHaveURL(`${baseUrl}/Attendances`);
        await expect(page.locator('table')).toContainText(testStatus);
    });

    test('should view details of the most recent attendance record', async ({ page }) => {
        await page.goto(`${baseUrl}/Attendances`);

        const detailsLink = page.locator('a[title="Details"]').last();
        await expect(detailsLink).toBeVisible({ timeout: 7000 });
        await detailsLink.click();

        await expect(page.getByRole('heading', { name: /Attendance Details/i })).toBeVisible();

        // Fix strict mode violation by explicitly checking known field positions
        const ddElements = page.locator('dd');

        await expect(ddElements.nth(0)).toContainText('2025'); // AttendanceDate
        await expect(ddElements.nth(1)).toContainText('08:00'); // InTime
        await expect(ddElements.nth(2)).toContainText('16:00'); // OutTime
        await expect(ddElements.nth(3)).toContainText('Test-'); // Status (unique value like Test-12345)
    });


    test('should edit the most recent attendance record', async ({ page }) => {
        await page.goto(`${baseUrl}/Attendances`);

        const editLink = page.locator('a[title="Edit"]').last();
        await expect(editLink).toBeVisible({ timeout: 7000 });
        await editLink.click();

        await expect(page.locator('h2')).toContainText('Edit Attendance');
        await page.locator('input[name="Status"]').fill(updatedStatus);

        await page.getByRole('button', { name: /save/i }).click();

        await expect(page).toHaveURL(`${baseUrl}/Attendances`);
        await expect(page.locator('table')).toContainText(updatedStatus);
    });

    test('should delete the most recent attendance record', async ({ page }) => {
        await page.goto(`${baseUrl}/Attendances`);

        const deleteLink = page.locator('a[title="Delete"]').last();
        await expect(deleteLink).toBeVisible({ timeout: 7000 });
        await deleteLink.click();

        await expect(page.locator('h1')).toContainText('Delete Attendance');
        await page.getByRole('button', { name: /delete/i }).click();

        await expect(page).toHaveURL(`${baseUrl}/Attendances`);
        await expect(page.locator('table')).not.toContainText(updatedStatus);
    });

});
