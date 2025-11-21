# Page snapshot

```yaml
- heading "StudentMS" [level=4]
- text: 👋 Welcome,
- strong
- navigation:
  - link " Dashboard":
    - /url: /Dashboard
  - text:  Students  Departments  Leave Applications  Attendance
  - link " Logout":
    - /url: /Auth/Logout
- heading " Delete Leave Request" [level=1]
- link " Back to List":
  - /url: /LeaveRequests
- heading "Are you sure you want to delete this leave request?" [level=4]
- term: Start Date
- definition: 2025-06-01
- term: End Date
- definition: 2025-06-04
- term: Leave Type
- definition: Sick Leave
- term: Reason
- definition: Sickness
- term: Status
- definition: Approved
- term: Applied On
- definition: 2025-06-22
- button " Confirm Delete"
- link "Cancel":
  - /url: /LeaveRequests
```