# Personal Finance Dashboard - Offline Assignment 2 Design Report

## Project Overview
The project extends the Assignment 1 Personal Finance Dashboard into a two-tab Windows Forms application. The Finance tab preserves the original income, expense, net balance, add transaction, delete transaction, validation, and transaction grid features. The new Debt Tracker tab adds debt records, payment tracking, automatic status calculation, row highlighting, and a debt summary bar.

## UI Design
The interface uses a fixed 900 x 620 form with `AutoScaleMode = Dpi`, `HighDpiMode.PerMonitorV2`, Segoe UI fonts, and layout containers instead of absolute positioning. A `TabControl` separates Finance and Debt Tracker workflows. Each tab uses a soft light background with white card-style panels, flat buttons, styled `DataGridView` controls, clear column headers, and consistent spacing. Labels and input fields are arranged with `TableLayoutPanel` so controls do not overlap at common Windows display scaling levels.

## Functional Design
Finance transactions are stored in an in-memory `List<Transaction>`. The user can add positive income or expense transactions, delete selected rows, and see total income, total expenses, and net balance. Debt records are stored in SQL Server. The user can add a debt, make partial or full payments through a modal `DebtPaymentForm`, delete debts, and view the current debt list. Outstanding amount is calculated as original amount minus amount paid. Status is computed as Paid, Overdue, or Pending based on outstanding amount and due date.

## Database Design
The database is named `PersonalFinanceDashboard` and is created automatically by `DebtRepository` using ADO.NET. The `Debts` table stores debt identity, name, type, original amount, interest rate, amount paid, and due date. The `DebtPayments` table stores payment identity, debt identity, payment amount, and payment date. A foreign key links `DebtPayments.DebtId` to `Debts.DebtId`. The project also includes `DatabaseSetup.sql` for manual setup if needed.

## Class Diagram Explanation
`Transaction` represents Assignment 1 finance transactions. `Debt` represents one debt record and includes computed `Outstanding` and `Status` properties. `DebtPayment` represents one payment against a debt. `DebtRepository` contains all database code, including table creation, adding debts, loading debts, adding payments, updating paid amounts, deleting debts, and finding a debt by id. `Form1` controls the main dashboard UI and refresh logic. `DebtPaymentForm` handles modal payment input and validation.

## Conclusion
The updated application keeps the Assignment 1 finance tracker intact and adds a complete database-backed debt management module. The design is cleaner, sharper, and more demo-ready, with validation, status highlighting, summary calculations, and DPI-aware layout choices.
