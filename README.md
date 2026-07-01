# Personal Finance Dashboard with Debt Management Module

A C# Windows Forms desktop application for tracking personal finances and managing debt records. The project was developed for CSE 3200 - Software Development V and extends a personal finance dashboard with a debt management module for Offline Assignment 2.

The application supports finance tracking, income and expense transactions, debt record management, partial and full debt payments, automatic balance and status calculation, and database storage for debt records.

## Features

### Finance Module

- Add income and expense transactions.
- Store transaction amount, category, type, date, and notes.
- View total income, total expenses, and net balance.
- Display transactions in a `DataGridView`.
- Delete selected transactions.
- Validate that transaction amounts are positive decimal values.
- Change net balance color based on positive or negative value.

### Debt Tracker Module

- Add debt records.
- Store creditor or debtor name.
- Store original debt amount.
- Store interest rate.
- Store due date.
- Select debt type: `I Owe` or `Owed to Me`.
- Display all debts in a `DataGridView`.
- Show original amount, amount paid, outstanding balance, due date, and status.
- Make partial or full payments using a modal child form.
- Automatically update outstanding balance after payment.
- Automatically calculate debt status as `Pending`, `Overdue`, or `Paid`.
- Highlight debt rows by status, including overdue rows.
- Show a summary bar with total debt outstanding, total owed to me, and net debt position.
- Delete selected debt records and their related payment records.

## Technologies Used

- C#
- Windows Forms
- .NET 8
- SQL Server LocalDB or SQL Server Express
- ADO.NET with `Microsoft.Data.SqlClient`
- Object-Oriented Programming

## Project Structure

```text
PersonalFinanceDashboard/
|
|-- Program.cs
|-- Form1.cs
|-- Form1.Designer.cs
|-- Transaction.cs
|-- Debt.cs
|-- DebtPayment.cs
|-- DebtRepository.cs
|-- DebtPaymentForm.cs
|-- DebtPaymentForm.Designer.cs
|-- ModernCardPanel.cs
|-- DatabaseSetup.sql
|-- PersonalFinanceDashboard.csproj
```

- `Program.cs` - Application entry point and high-DPI setup.
- `Form1.cs` - Main application logic for finance tracking and debt management.
- `Form1.Designer.cs` - Main form user interface design.
- `Transaction.cs` - Model class for finance transactions.
- `Debt.cs` - Model class for debt records, including outstanding balance and status calculation.
- `DebtPayment.cs` - Model class for debt payments.
- `DebtRepository.cs` - Handles database creation and database operations for debts and payments.
- `DebtPaymentForm.cs` - Logic for the modal payment child form.
- `DebtPaymentForm.Designer.cs` - User interface design for the payment form.
- `ModernCardPanel.cs` - Custom panel used for dashboard-style summary cards.
- `DatabaseSetup.sql` - SQL script for creating the project database tables.
- `PersonalFinanceDashboard.csproj` - Project configuration and package references.

## Database Design

Debt-related data is stored in a SQL Server database named `PersonalFinanceDashboard`. The application attempts to use SQL Server Express first and then SQL Server LocalDB if available.

### `Debts` Table

- `DebtId`
- `Name`
- `Type`
- `OriginalAmount`
- `InterestRate`
- `AmountPaid`
- `DueDate`

### `DebtPayments` Table

- `PaymentId`
- `DebtId`
- `PaymentAmount`
- `PaymentDate`

`DebtId` is used as a foreign key in the `DebtPayments` table to connect each payment with its related debt record.

## How It Works

### Finance Module

1. The user enters amount, category, transaction type, date, and notes.
2. The user clicks **Add Transaction**.
3. The application validates that the amount is a positive decimal number.
4. The transaction is added to the transaction grid.
5. Total income, total expenses, and net balance are updated automatically.

### Debt Module

1. The user adds a debt record with name, type, amount, interest rate, and due date.
2. The debt appears in the Debt Tracker grid.
3. The user clicks **Make Payment** to open the modal payment form.
4. The user selects a debt and enters a payment amount.
5. The application validates that the payment is positive and does not exceed the outstanding balance.
6. The payment is saved in the database.
7. The debt's amount paid, outstanding balance, and status are updated automatically.

## Debt Status Rules

- `Paid`: Outstanding balance is `0`.
- `Overdue`: Due date has passed and outstanding balance is greater than `0`.
- `Pending`: Due date has not passed and outstanding balance is greater than `0`.

## Validation Rules

- Amount must be a positive decimal number.
- Interest rate must be between `0` and `100`.
- Payment amount must be positive.
- Payment amount cannot exceed the selected debt's outstanding balance.
- Required fields cannot be empty.
- Invalid input is shown using a `MessageBox`.

## User Interface Design

- Fixed-size, non-resizable main form.
- `TabControl` with Finance and Debt Tracker tabs.
- Clean dashboard-style layout.
- Summary cards for important totals.
- Styled `DataGridView` controls for transaction and debt records.
- Modal `DebtPaymentForm` for recording payments.
- High-DPI support for clearer rendering.
- Proper spacing to avoid overlapping labels and controls.

## How to Run

1. Open the solution or project file in Visual Studio.
2. Restore NuGet packages and build the project.
3. Make sure SQL Server LocalDB or SQL Server Express is installed and running.
4. Run the application.
5. Use the Finance tab to add income and expense records.
6. Use the Debt Tracker tab to add debts and make payments.

## Demo Scenario

- Add an `I Owe` debt.
- Make a partial payment.
- Check that the outstanding balance decreases.
- Make the remaining full payment.
- Check that the status changes to `Paid`.
- Add another debt with a past due date.
- Check that the status becomes `Overdue`.

## Learning Outcomes

- Windows Forms UI design.
- Event handling.
- `DataGridView` usage.
- Input validation.
- Object-oriented programming.
- Database operations using a repository class.
- Modal form handling.
- Basic financial calculation logic.

## Author

Name:

Student ID:

Course:

University:
