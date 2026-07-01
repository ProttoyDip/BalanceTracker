using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace PersonalFinanceDashboard
{
    public partial class Form1 : Form
    {
        private readonly List<Transaction> transactions = new List<Transaction>();
        private readonly DebtRepository debtRepository = new DebtRepository();
        private List<Debt> debts = new List<Debt>();
        private bool databaseReady;

        public Form1()
        {
            InitializeComponent();
            SetupTransactionGrid();
            SetupDebtGrid();
            Load += Form1_Load;
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            try
            {
                debtRepository.InitializeDatabase();
                databaseReady = true;
                LoadTransactions();
                LoadDebts();
                RefreshFinanceView();
                RefreshDebtView();
            }
            catch (Exception ex)
            {
                databaseReady = false;
                MessageBox.Show(
                    "Database connection failed. Please check that SQL Server Express is running.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                RefreshFinanceView();
                RefreshDebtView();
            }
        }

        private void SetupTransactionGrid()
        {
            dgvTransactions.Columns.Clear();
            dgvTransactions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTransactions.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvTransactions.ColumnHeadersHeight = 38;
            dgvTransactions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvTransactions.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvTransactions.RowTemplate.Height = 31;

            dgvTransactions.Columns.Add("Date", "Date");
            dgvTransactions.Columns.Add("Type", "Type");
            dgvTransactions.Columns.Add("Category", "Category");
            dgvTransactions.Columns.Add("Amount", "Amount");
            dgvTransactions.Columns.Add("Notes", "Notes");

            dgvTransactions.Columns["Date"].FillWeight = 80;
            dgvTransactions.Columns["Type"].FillWeight = 80;
            dgvTransactions.Columns["Category"].FillWeight = 105;
            dgvTransactions.Columns["Amount"].FillWeight = 90;
            dgvTransactions.Columns["Notes"].FillWeight = 165;
            dgvTransactions.Columns["Type"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvTransactions.Columns["Amount"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvTransactions.Columns["Amount"].DefaultCellStyle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);

            foreach (DataGridViewColumn column in dgvTransactions.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            dgvTransactions.CellFormatting -= dgvTransactions_CellFormatting;
            dgvTransactions.CellFormatting += dgvTransactions_CellFormatting;
            dgvTransactions.CellPainting -= dgvTransactions_CellPainting;
            dgvTransactions.CellPainting += dgvTransactions_CellPainting;
        }

        private void SetupDebtGrid()
        {
            dgvDebts.Columns.Clear();
            dgvDebts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgvDebts.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvDebts.ColumnHeadersHeight = 40;
            dgvDebts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvDebts.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvDebts.RowTemplate.Height = 32;

            dgvDebts.Columns.Add("Name", "Name");
            dgvDebts.Columns.Add("Type", "Type");
            dgvDebts.Columns.Add("OriginalAmount", "Original Amount");
            dgvDebts.Columns.Add("AmountPaid", "Amount Paid");
            dgvDebts.Columns.Add("Outstanding", "Outstanding");
            dgvDebts.Columns.Add("DueDate", "Due Date");
            dgvDebts.Columns.Add("Status", "Status");

            dgvDebts.Columns["Name"].Width = 110;
            dgvDebts.Columns["Type"].Width = 90;
            dgvDebts.Columns["OriginalAmount"].Width = 95;
            dgvDebts.Columns["AmountPaid"].Width = 90;
            dgvDebts.Columns["Outstanding"].Width = 100;
            dgvDebts.Columns["DueDate"].Width = 90;
            dgvDebts.Columns["Status"].Width = 80;

            foreach (DataGridViewColumn column in dgvDebts.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
                column.Resizable = DataGridViewTriState.False;
            }
        }

        private void btnAddTransaction_Click(object? sender, EventArgs e)
        {
            if (!databaseReady)
            {
                ShowDatabaseUnavailableMessage();
                return;
            }

            if (!TryReadPositiveDecimal(txtAmount.Text, out decimal amount))
            {
                MessageBox.Show("Please enter a positive decimal amount.", "Invalid Amount", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAmount.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(cmbCategory.Text))
            {
                MessageBox.Show("Please enter a category.", "Invalid Category", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCategory.Focus();
                return;
            }

            Transaction transaction = new Transaction
            {
                Type = rbIncome.Checked ? "Income" : "Expense",
                Amount = amount,
                Category = cmbCategory.Text.Trim(),
                Date = dtpTransactionDate.Value.Date,
                Note = txtNotes.Text.Trim()
            };

            try
            {
                debtRepository.AddTransaction(transaction);
                ClearTransactionInputs();
                LoadTransactions();
                RefreshFinanceView();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not add transaction.\n\n" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteTransaction_Click(object? sender, EventArgs e)
        {
            if (!databaseReady)
            {
                ShowDatabaseUnavailableMessage();
                return;
            }

            if (dgvTransactions.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a transaction to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            object? tag = dgvTransactions.SelectedRows[0].Tag;
            if (tag == null)
            {
                return;
            }

            try
            {
                int transactionId = Convert.ToInt32(tag);
                debtRepository.DeleteTransaction(transactionId);
                LoadTransactions();
                RefreshFinanceView();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not delete transaction.\n\n" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddDebt_Click(object? sender, EventArgs e)
        {
            if (!databaseReady)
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
                DueDate = dtpDebtDueDate.Value.Date
            };

            try
            {
                debtRepository.AddDebt(debt);
                ClearDebtInputs();
                LoadDebts();
                RefreshDebtView();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not add debt.\n\n" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMakePayment_Click(object? sender, EventArgs e)
        {
            if (!databaseReady)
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
                LoadDebts();
                RefreshDebtView();
            }
        }

        private void btnDeleteDebt_Click(object? sender, EventArgs e)
        {
            if (!databaseReady)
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
                LoadDebts();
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
                    transaction.Date.ToShortDateString(),
                    transaction.Type,
                    transaction.Category,
                    transaction.Amount,
                    transaction.Note);

                DataGridViewRow row = dgvTransactions.Rows[rowIndex];
                row.Tag = transaction.TransactionId;
            }

            decimal totalIncome = transactions
                .Where(transaction => transaction.Type == "Income")
                .Sum(transaction => transaction.Amount);

            decimal totalExpenses = transactions
                .Where(transaction => transaction.Type == "Expense")
                .Sum(transaction => transaction.Amount);

            decimal netBalance = totalIncome - totalExpenses;

            lblTotalIncomeValue.Text = FormatCurrency(totalIncome);
            lblTotalExpensesValue.Text = FormatCurrency(totalExpenses);
            lblNetBalanceValue.Text = FormatCurrency(netBalance);
            lblTotalIncomeValue.ForeColor = Color.FromArgb(36, 121, 87);
            lblTotalExpensesValue.ForeColor = Color.FromArgb(176, 58, 46);
            lblNetBalanceValue.ForeColor = netBalance >= 0 ? Color.FromArgb(36, 121, 87) : Color.FromArgb(176, 58, 46);
        }

        private void RefreshDebtView()
        {
            dgvDebts.Rows.Clear();

            if (!databaseReady)
            {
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
                ApplyDebtTypeStyle(row, debt.Type);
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

        private void dgvTransactions_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.CellStyle == null)
            {
                return;
            }

            string columnName = dgvTransactions.Columns[e.ColumnIndex].Name;
            if (columnName != "Amount")
            {
                return;
            }

            string type = Convert.ToString(dgvTransactions.Rows[e.RowIndex].Cells["Type"].Value, CultureInfo.CurrentCulture) ?? string.Empty;
            if (!TryReadDecimal(Convert.ToString(e.Value, CultureInfo.CurrentCulture) ?? string.Empty, out decimal amount))
            {
                return;
            }

            bool isIncome = type == "Income";
            e.Value = FormatTransactionAmount(amount, isIncome);
            e.CellStyle.ForeColor = isIncome ? Color.FromArgb(31, 129, 78) : Color.FromArgb(176, 58, 46);
            e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;
            e.FormattingApplied = true;
        }

        private void dgvTransactions_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.CellStyle == null || e.Graphics == null || dgvTransactions.Columns[e.ColumnIndex].Name != "Type")
            {
                return;
            }

            string type = Convert.ToString(e.Value, CultureInfo.CurrentCulture) ?? string.Empty;
            bool isIncome = type == "Income";
            bool isExpense = type == "Expense";
            if (!isIncome && !isExpense)
            {
                return;
            }

            e.Handled = true;
            bool selected = (e.State & DataGridViewElementStates.Selected) == DataGridViewElementStates.Selected;
            Color cellBackColor = selected ? dgvTransactions.DefaultCellStyle.SelectionBackColor : e.CellStyle.BackColor;
            if (cellBackColor == Color.Empty)
            {
                cellBackColor = Color.White;
            }

            using SolidBrush cellBackBrush = new SolidBrush(cellBackColor);
            e.Graphics.FillRectangle(cellBackBrush, e.CellBounds);

            using Pen borderPen = new Pen(dgvTransactions.GridColor);
            e.Graphics.DrawLine(borderPen, e.CellBounds.Left, e.CellBounds.Bottom - 1, e.CellBounds.Right, e.CellBounds.Bottom - 1);

            Color badgeBackColor = isIncome ? Color.FromArgb(224, 247, 233) : Color.FromArgb(255, 232, 232);
            Color badgeTextColor = isIncome ? Color.FromArgb(31, 129, 78) : Color.FromArgb(176, 58, 46);
            Font cellFont = e.CellStyle.Font ?? dgvTransactions.Font;
            Size textSize = TextRenderer.MeasureText(type, cellFont);
            int badgeWidth = Math.Min(e.CellBounds.Width - 12, Math.Max(66, textSize.Width + 20));
            int badgeHeight = 22;
            Rectangle badgeBounds = new Rectangle(
                e.CellBounds.Left + (e.CellBounds.Width - badgeWidth) / 2,
                e.CellBounds.Top + (e.CellBounds.Height - badgeHeight) / 2,
                badgeWidth,
                badgeHeight);

            SmoothingMode originalSmoothingMode = e.Graphics.SmoothingMode;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using GraphicsPath badgePath = CreateRoundedRectanglePath(badgeBounds, 11);
            using SolidBrush badgeBrush = new SolidBrush(badgeBackColor);
            e.Graphics.FillPath(badgeBrush, badgePath);
            e.Graphics.SmoothingMode = originalSmoothingMode;

            using Font badgeFont = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold, GraphicsUnit.Point);
            TextRenderer.DrawText(
                e.Graphics,
                type,
                badgeFont,
                badgeBounds,
                badgeTextColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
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

        private void ApplyDebtTypeStyle(DataGridViewRow row, string type)
        {
            DataGridViewCell typeCell = row.Cells["Type"];

            if (type == "I Owe")
            {
                typeCell.Style.BackColor = Color.FromArgb(255, 231, 231);
                typeCell.Style.ForeColor = Color.FromArgb(152, 45, 45);
                typeCell.Style.SelectionBackColor = Color.FromArgb(245, 194, 194);
                typeCell.Style.SelectionForeColor = Color.FromArgb(112, 31, 31);
            }
            else if (type == "Owed to Me")
            {
                typeCell.Style.BackColor = Color.FromArgb(226, 246, 232);
                typeCell.Style.ForeColor = Color.FromArgb(31, 111, 70);
                typeCell.Style.SelectionBackColor = Color.FromArgb(184, 226, 198);
                typeCell.Style.SelectionForeColor = Color.FromArgb(23, 82, 52);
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
            txtAmount.Clear();
            cmbCategory.SelectedIndex = -1;
            txtNotes.Clear();
            dtpTransactionDate.Value = DateTime.Today;
            rbIncome.Checked = true;
            txtAmount.Focus();
        }

        private void ClearDebtInputs()
        {
            txtDebtName.Clear();
            txtDebtAmount.Clear();
            txtInterestRate.Clear();
            dtpDebtDueDate.Value = DateTime.Today;
            cmbDebtType.SelectedIndex = -1;
            txtDebtName.Focus();
        }

        private void ShowDatabaseUnavailableMessage()
        {
            MessageBox.Show(
                "Database connection failed. Please check that SQL Server Express is running.",
                "Database Unavailable",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        private void LoadTransactions()
        {
            try
            {
                transactions.Clear();
                transactions.AddRange(debtRepository.GetAllTransactions());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load transactions.\n\n" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDebts()
        {
            try
            {
                debts = debtRepository.GetAllDebts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load debts.\n\n" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ResetDebtSummary();
            }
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

        private static string FormatTransactionAmount(decimal amount, bool isIncome)
        {
            string sign = isIncome ? "+" : "\u2212";
            return sign + "\u09F3 " + amount.ToString("N0", CultureInfo.CurrentCulture);
        }

        private static GraphicsPath CreateRoundedRectanglePath(Rectangle bounds, int radius)
        {
            int diameter = radius * 2;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
