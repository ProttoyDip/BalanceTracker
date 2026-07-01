using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace PersonalFinanceDashboard
{
    public partial class Form1 : Form
    {
        private readonly List<Transaction> transactions = new List<Transaction>();
        private DebtRepository? debtRepository;
        private List<Debt> debts = new List<Debt>();

        public Form1()
        {
            InitializeComponent();
            SetupTransactionGrid();
            SetupDebtGrid();
            InitializeDebtRepository();
            RefreshFinanceView();
            RefreshDebtView();
        }

        private void InitializeDebtRepository()
        {
            try
            {
                debtRepository = new DebtRepository();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Debt database could not be initialized.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void SetupTransactionGrid()
        {
            dgvTransactions.Columns.Clear();
            dgvTransactions.Columns.Add("Type", "Type");
            dgvTransactions.Columns.Add("Category", "Category");
            dgvTransactions.Columns.Add("Amount", "Amount");
            dgvTransactions.Columns.Add("Date", "Date");
            dgvTransactions.Columns.Add("Note", "Note");

            dgvTransactions.Columns["Type"].FillWeight = 80;
            dgvTransactions.Columns["Category"].FillWeight = 115;
            dgvTransactions.Columns["Amount"].FillWeight = 95;
            dgvTransactions.Columns["Date"].FillWeight = 85;
            dgvTransactions.Columns["Note"].FillWeight = 160;
        }

        private void SetupDebtGrid()
        {
            dgvDebts.Columns.Clear();
            dgvDebts.Columns.Add("Name", "Name");
            dgvDebts.Columns.Add("Type", "Type");
            dgvDebts.Columns.Add("OriginalAmount", "Original Amount");
            dgvDebts.Columns.Add("AmountPaid", "Amount Paid");
            dgvDebts.Columns.Add("Outstanding", "Outstanding");
            dgvDebts.Columns.Add("DueDate", "Due Date");
            dgvDebts.Columns.Add("Status", "Status");

            dgvDebts.Columns["Name"].FillWeight = 140;
            dgvDebts.Columns["Type"].FillWeight = 92;
            dgvDebts.Columns["OriginalAmount"].FillWeight = 104;
            dgvDebts.Columns["AmountPaid"].FillWeight = 96;
            dgvDebts.Columns["Outstanding"].FillWeight = 104;
            dgvDebts.Columns["DueDate"].FillWeight = 88;
            dgvDebts.Columns["Status"].FillWeight = 82;
        }

        private void btnAddTransaction_Click(object? sender, EventArgs e)
        {
            if (!TryReadPositiveDecimal(txtFinanceAmount.Text, out decimal amount))
            {
                MessageBox.Show("Please enter a positive decimal amount.", "Invalid Amount", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFinanceAmount.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFinanceCategory.Text))
            {
                MessageBox.Show("Please enter a category.", "Invalid Category", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFinanceCategory.Focus();
                return;
            }

            Transaction transaction = new Transaction
            {
                Type = cmbFinanceType.Text,
                Amount = amount,
                Category = txtFinanceCategory.Text.Trim(),
                Date = dtpFinanceDate.Value.Date,
                Note = txtFinanceNote.Text.Trim()
            };

            transactions.Add(transaction);
            ClearTransactionInputs();
            RefreshFinanceView();
        }

        private void btnDeleteTransaction_Click(object? sender, EventArgs e)
        {
            if (dgvTransactions.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a transaction to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int index = dgvTransactions.SelectedRows[0].Index;
            if (index >= 0 && index < transactions.Count)
            {
                transactions.RemoveAt(index);
                RefreshFinanceView();
            }
        }

        private void btnAddDebt_Click(object? sender, EventArgs e)
        {
            if (debtRepository == null)
            {
                ShowDatabaseUnavailableMessage();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDebtName.Text))
            {
                MessageBox.Show("Name cannot be empty.", "Invalid Name", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDebtName.Focus();
                return;
            }

            if (!TryReadPositiveDecimal(txtDebtAmount.Text, out decimal amount))
            {
                MessageBox.Show("Total debt amount must be a positive decimal.", "Invalid Amount", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDebtAmount.Focus();
                return;
            }

            if (!TryReadDecimal(txtInterestRate.Text, out decimal interestRate) || interestRate < 0 || interestRate > 100)
            {
                MessageBox.Show("Interest rate must be a decimal between 0 and 100.", "Invalid Interest Rate", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtInterestRate.Focus();
                return;
            }

            if (cmbDebtType.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a debt type.", "Invalid Debt Type", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbDebtType.Focus();
                return;
            }

            Debt debt = new Debt
            {
                Name = txtDebtName.Text.Trim(),
                Type = cmbDebtType.Text,
                OriginalAmount = amount,
                InterestRate = interestRate,
                AmountPaid = 0,
                DueDate = dtpDueDate.Value.Date
            };

            try
            {
                debtRepository.AddDebt(debt);
                ClearDebtInputs();
                RefreshDebtView();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not add debt.\n\n" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMakePayment_Click(object? sender, EventArgs e)
        {
            if (debtRepository == null)
            {
                ShowDatabaseUnavailableMessage();
                return;
            }

            RefreshDebtView();

            List<Debt> payableDebts = debts.Where(debt => debt.Outstanding > 0).ToList();
            if (payableDebts.Count == 0)
            {
                MessageBox.Show("There are no unpaid debts available for payment.", "No Payable Debts", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using DebtPaymentForm paymentForm = new DebtPaymentForm(payableDebts, debtRepository);
            if (paymentForm.ShowDialog(this) == DialogResult.OK)
            {
                RefreshDebtView();
            }
        }

        private void btnDeleteDebt_Click(object? sender, EventArgs e)
        {
            if (debtRepository == null)
            {
                ShowDatabaseUnavailableMessage();
                return;
            }

            Debt? selectedDebt = GetSelectedDebt();
            if (selectedDebt == null)
            {
                MessageBox.Show("Please select a debt to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Delete debt record for {selectedDebt.Name}?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                debtRepository.DeleteDebt(selectedDebt.DebtId);
                RefreshDebtView();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not delete debt.\n\n" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshFinanceView()
        {
            dgvTransactions.Rows.Clear();

            foreach (Transaction transaction in transactions)
            {
                int rowIndex = dgvTransactions.Rows.Add(
                    transaction.Type,
                    transaction.Category,
                    FormatCurrency(transaction.Amount),
                    transaction.Date.ToShortDateString(),
                    transaction.Note);

                DataGridViewRow row = dgvTransactions.Rows[rowIndex];
                if (transaction.Type == "Income")
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(235, 248, 239);
                }
                else
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 241, 241);
                }
            }

            decimal totalIncome = transactions
                .Where(transaction => transaction.Type == "Income")
                .Sum(transaction => transaction.Amount);

            decimal totalExpenses = transactions
                .Where(transaction => transaction.Type == "Expense")
                .Sum(transaction => transaction.Amount);

            decimal netBalance = totalIncome - totalExpenses;

            lblTotalIncome.Text = FormatCurrency(totalIncome);
            lblTotalExpenses.Text = FormatCurrency(totalExpenses);
            lblNetBalance.Text = FormatCurrency(netBalance);
            lblNetBalance.ForeColor = netBalance >= 0 ? Color.FromArgb(36, 121, 87) : Color.FromArgb(176, 58, 46);
        }

        private void RefreshDebtView()
        {
            dgvDebts.Rows.Clear();

            if (debtRepository == null)
            {
                ResetDebtSummary();
                return;
            }

            try
            {
                debts = debtRepository.GetAllDebts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load debts.\n\n" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ResetDebtSummary();
                return;
            }

            foreach (Debt debt in debts)
            {
                int rowIndex = dgvDebts.Rows.Add(
                    debt.Name,
                    debt.Type,
                    FormatCurrency(debt.OriginalAmount),
                    FormatCurrency(debt.AmountPaid),
                    FormatCurrency(debt.Outstanding),
                    debt.DueDate.ToShortDateString(),
                    debt.Status);

                DataGridViewRow row = dgvDebts.Rows[rowIndex];
                row.Tag = debt.DebtId;
                ApplyDebtRowColor(row, debt.Status);
            }

            RefreshDebtSummary();
        }

        private void RefreshDebtSummary()
        {
            decimal totalDebtOutstanding = debts
                .Where(debt => debt.Type == "I Owe")
                .Sum(debt => debt.Outstanding);

            decimal totalOwedToMe = debts
                .Where(debt => debt.Type == "Owed to Me")
                .Sum(debt => debt.Outstanding);

            decimal netDebtPosition = totalOwedToMe - totalDebtOutstanding;

            lblTotalDebtOutstanding.Text = FormatCurrency(totalDebtOutstanding);
            lblTotalOwedToMe.Text = FormatCurrency(totalOwedToMe);
            lblNetDebtPosition.Text = FormatCurrency(netDebtPosition);
            lblNetDebtPosition.ForeColor = netDebtPosition >= 0 ? Color.FromArgb(36, 121, 87) : Color.FromArgb(176, 58, 46);
        }

        private void ResetDebtSummary()
        {
            debts = new List<Debt>();
            lblTotalDebtOutstanding.Text = FormatCurrency(0);
            lblTotalOwedToMe.Text = FormatCurrency(0);
            lblNetDebtPosition.Text = FormatCurrency(0);
            lblNetDebtPosition.ForeColor = Color.FromArgb(36, 121, 87);
        }

        private void ApplyDebtRowColor(DataGridViewRow row, string status)
        {
            if (status == "Paid")
            {
                row.DefaultCellStyle.BackColor = Color.FromArgb(226, 246, 232);
            }
            else if (status == "Overdue")
            {
                row.DefaultCellStyle.BackColor = Color.FromArgb(255, 229, 229);
            }
            else
            {
                row.DefaultCellStyle.BackColor = Color.FromArgb(255, 249, 224);
            }
        }

        private Debt? GetSelectedDebt()
        {
            if (dgvDebts.SelectedRows.Count == 0)
            {
                return null;
            }

            object? tag = dgvDebts.SelectedRows[0].Tag;
            if (tag == null)
            {
                return null;
            }

            int debtId = Convert.ToInt32(tag);
            return debts.FirstOrDefault(debt => debt.DebtId == debtId);
        }

        private void ClearTransactionInputs()
        {
            txtFinanceAmount.Clear();
            txtFinanceCategory.Clear();
            txtFinanceNote.Clear();
            dtpFinanceDate.Value = DateTime.Today;
            cmbFinanceType.SelectedIndex = 0;
            txtFinanceAmount.Focus();
        }

        private void ClearDebtInputs()
        {
            txtDebtName.Clear();
            txtDebtAmount.Clear();
            txtInterestRate.Clear();
            dtpDueDate.Value = DateTime.Today;
            cmbDebtType.SelectedIndex = -1;
            txtDebtName.Focus();
        }

        private void ShowDatabaseUnavailableMessage()
        {
            MessageBox.Show(
                "Debt database is not available. Please make sure SQL Server Express or LocalDB is running.",
                "Database Unavailable",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        private static bool TryReadPositiveDecimal(string text, out decimal value)
        {
            return TryReadDecimal(text, out value) && value > 0;
        }

        private static bool TryReadDecimal(string text, out decimal value)
        {
            if (decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out value))
            {
                return true;
            }

            return decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out value);
        }

        private static string FormatCurrency(decimal amount)
        {
            return "Tk " + amount.ToString("N2", CultureInfo.CurrentCulture);
        }
    }
}
