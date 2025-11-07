# 🕒 Employee Timesheet Tracker

A simple C# console application to record, manage, and summarize employee working hours.  
It allows users to add timesheet entries, list them, save/load data from a CSV file, and view summary reports.

---

## 🚀 Features

- Add new employee work entries
- Automatically calculate total pay (`Hours × RatePerHour`)
- Save timesheets to a CSV file
- Load timesheets from a CSV file
- Display all entries
- Show total hours and total pay for all employees
- Show per-employee summaries

---

## 🧩 How It Works

Each timesheet entry contains:
- **Employee Name**
- **Date** (in `yyyy-MM-dd` format)
- **Hours Worked**
- **Rate Per Hour**
- **Total Pay** (calculated automatically)

The application stores data in a CSV file named `timesheets.csv`.

---

## 📂 CSV Format

Example `timesheets.csv`:
```csv
EmployeeName,Date,Hours,RatePerHour
Alice,2025-11-01,8,20
Bob,2025-11-02,7.5,18
