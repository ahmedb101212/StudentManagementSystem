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
- heading " Edit Leave Request" [level=1]
- link " Back to List":
  - /url: /LeaveRequests
- text: StartDate
- textbox "StartDate": 2025-06-01
- text: EndDate
- textbox "EndDate": 2025-06-04
- text: LeaveType
- combobox "LeaveType":
  - option "-- Select Leave Type --"
  - option "Sick Leave" [selected]
  - option "Casual Leave"
  - option "Earned Leave"
- text: Reason
- textbox "Reason": Sickness
- text: Status
- combobox "Status":
  - option "-- Select Status --"
  - option "Pending"
  - option "Approved" [selected]
  - option "Rejected"
- text: AppliedOn
- textbox "AppliedOn": 2025-06-22
- button " Save"
```