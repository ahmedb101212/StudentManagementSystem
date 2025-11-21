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
- heading " Create Leave Request" [level=1]
- text: StartDate
- textbox "StartDate": 2025-07-01
- text: EndDate
- textbox "EndDate": 2025-07-05
- text: LeaveType
- combobox "LeaveType":
  - option "-- Select Leave Type --" [selected]
  - option "Sick Leave"
  - option "Casual Leave"
  - option "Academic Leave"
- text: Reason
- textbox "Reason"
- text: Status
- combobox "Status":
  - option "Pending" [selected]
  - option "Approved"
  - option "Rejected"
- text: AppliedOn
- textbox "AppliedOn"
- button " Submit Request"
- link "Back to List":
  - /url: /LeaveRequests
```