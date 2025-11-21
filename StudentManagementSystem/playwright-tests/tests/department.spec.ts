import { test, expect } from '@playwright/test';

const baseUrl = 'http://localhost:5105'; // adjust if your dev server uses a different port

test.describe('Department CRUD', () => {
    const testDeptName = `TestDept-${Date.now()}`;

    test('should create a new department', async ({ page }) => {
        await page.goto(`${baseUrl}/Departments/Create`);

        // Fill the form
        await page.getByLabel('DepartmentName').fill(testDeptName);

        // Click the 'Create' button instead of 'Save'
        await page.getByRole('button', { name: /Create/i }).click();

        // Wait for redirect and assert
        await expect(page).toHaveURL(`${baseUrl}/Departments`);
        await page.reload(); // Ensures fresh data
        await expect(page.locator('table')).toContainText(testDeptName);
    });

    test('should view details of the most recent department', async ({ page }) => {
        await page.goto(`${baseUrl}/Departments`);

        const detailsLink = page.locator('a[title="Details"]').last();
        await expect(detailsLink).toBeVisible({ timeout: 7000 });
        await detailsLink.click();

        await expect(page.getByRole('heading', { name: /Department Details/i })).toBeVisible();

        const dd = page.locator('dd').first();
        await expect(dd).toHaveText(testDeptName);
    });

    test('should edit the most recent department', async ({ page }) => {
        await page.goto(`${baseUrl}/Departments`);

        const editLink = page.locator('a[title="Edit"]').last();
        await expect(editLink).toBeVisible({ timeout: 7000 });
        await editLink.click();

        await expect(page.getByRole('heading', { name: /Edit Department/i })).toBeVisible();

        const updatedName = `${testDeptName}-Updated`;
        await page.getByLabel('DepartmentName').fill(updatedName);
        await page.getByRole('button', { name: /Save/i }).click();

        await expect(page).toHaveURL(`${baseUrl}/Departments`);
        await expect(page.locator('table')).toContainText(updatedName);
    });

    test('should delete the most recent department', async ({ page }) => {
        await page.goto(`${baseUrl}/Departments`);

        const deleteLink = page.locator('a[title="Delete"]').last();
        await expect(deleteLink).toBeVisible({ timeout: 7000 });
        await deleteLink.click();

        await expect(page.getByRole('heading', { name: /Delete Department/i })).toBeVisible();
        await page.getByRole('button', { name: /Delete/i }).click();

        await expect(page).toHaveURL(`${baseUrl}/Departments`);
        await expect(page.locator('table')).not.toContainText(testDeptName); // or updatedName
    });
});
