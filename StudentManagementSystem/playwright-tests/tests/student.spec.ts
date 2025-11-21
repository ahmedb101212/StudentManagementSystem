import { test, expect } from '@playwright/test';

const baseUrl = 'http://localhost:5105';

test('should create a new student', async ({ page }) => {
    test.info().annotations.push(
        { type: 'feature', description: 'Student Management' },
        { type: 'severity', description: 'critical' },
        { type: 'owner', description: 'Ahmed Bilal' },
        { type: 'description', description: 'Creates a new student using the student creation form' }
    );

    await test.step('Navigate to Create Student Page', async () => {
        await page.goto(`${baseUrl}/Students/Create`);
    });

    await test.step('Fill student form fields', async () => {
        await page.fill('input[name="FullName"]', 'Ahmed Bilal');
        await page.fill('input[name="Email"]', 'ahmed@example.com');
        await page.fill('input[name="Phone"]', '1234567890');
        await page.fill('input[name="Address"]', '123 Main Street');
        await page.selectOption('select[name="Gender"]', 'Male');
        await page.fill('input[name="DateOfBirth"]', '2001-01-01');
        await page.fill('input[name="EnrollmentDate"]', '2024-09-01');
        await page.fill('input[name="Major"]', 'Computer Science');
        await page.selectOption('select[name="Status"]', 'Active');
        await page.fill('input[name="CreatedAt"]', '2025-06-21T14:00');
    });

    await test.step('Submit the student form', async () => {
        await page.click('button[type="submit"]');
    });

    await test.step('Verify redirection to Students list', async () => {
        await expect(page).toHaveURL(`${baseUrl}/Students`);
        await expect(page.locator('body')).toContainText('Ahmed Bilal');
    });
});

test('should view student details', async ({ page }) => {
    await test.step('Navigate to Students list and wait for details link', async () => {
        await page.goto(`${baseUrl}/Students`);
        await page.waitForSelector('a[href*="/Students/Details/"]');
    });

    await test.step('Click last Details link', async () => {
        const detailsLink = page.locator('a[href*="/Students/Details/"]').last();
        await expect(detailsLink).toBeVisible();
        await detailsLink.click();
    });

    await test.step('Verify student details page', async () => {
        await expect(page.locator('h1')).toContainText('Student Details');
        await expect(page.locator('body')).toContainText('Ahmed Bilal');
    });
});

test('should update the most recent student', async ({ page }) => {
    await test.step('Navigate to Students list and wait for edit link', async () => {
        await page.goto(`${baseUrl}/Students`);
        await page.waitForSelector('a[href*="/Students/Edit/"]');
    });

    await test.step('Click last Edit link and update form', async () => {
        const editLink = page.locator('a[href*="/Students/Edit/"]').last();
        await expect(editLink).toBeVisible();
        await editLink.click();

        await page.fill('input[name="FullName"]', 'Ahmed Bilal Updated');
        await page.click('button[type="submit"]');
    });

    await test.step('Verify update in Students list', async () => {
        await expect(page).toHaveURL(`${baseUrl}/Students`);
        await expect(page.locator('body')).toContainText('Ahmed Bilal Updated');
    });
});

test('should delete the most recent student', async ({ page }) => {
    await test.step('Navigate to Students list and wait for delete link', async () => {
        await page.goto(`${baseUrl}/Students`);
        await page.waitForSelector('a[href*="/Students/Delete/"]');
    });

    await test.step('Click last Delete link and confirm', async () => {
        const deleteLink = page.locator('a[href*="/Students/Delete/"]').last();
        await expect(deleteLink).toBeVisible();
        await deleteLink.click();

        await expect(page.locator('h2')).toContainText('Delete');
        await page.click('button[type="submit"]');
    });

    await test.step('Verify student removed from list', async () => {
        await expect(page).toHaveURL(`${baseUrl}/Students`);
        await expect(page.locator('body')).not.toContainText('Ahmed Bilal Updated');
    });
});
