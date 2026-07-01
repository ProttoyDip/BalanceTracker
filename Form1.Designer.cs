#nullable enable

using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace PersonalFinanceDashboard
{
    partial class Form1
    {
        private IContainer? components = null;

        private Label lblMainTitle = null!;
        private TabControl tabMain = null!;
        private TabPage tabFinance = null!;
        private TabPage tabDebtTracker = null!;

        private Label lblTotalIncomeValue = null!;
        private Label lblTotalExpensesValue = null!;
        private Label lblNetBalanceValue = null!;
        private TextBox txtAmount = null!;
        private ComboBox cmbCategory = null!;
        private RadioButton rbIncome = null!;
        private RadioButton rbExpense = null!;
        private DateTimePicker dtpTransactionDate = null!;
        private TextBox txtNotes = null!;
        private Button btnAddTransaction = null!;
        private Button btnDeleteTransaction = null!;
        private DataGridView dgvTransactions = null!;

        private TextBox txtDebtName = null!;
        private TextBox txtDebtAmount = null!;
        private TextBox txtInterestRate = null!;
        private DateTimePicker dtpDebtDueDate = null!;
        private ComboBox cmbDebtType = null!;
        private Button btnAddDebt = null!;
        private Button btnMakePayment = null!;
        private Button btnDeleteDebt = null!;
        private DataGridView dgvDebts = null!;
        private Label lblTotalDebtOutstanding = null!;
        private Label lblTotalOwedToMe = null!;
        private Label lblNetDebtPosition = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new Container();

            SuspendLayout();

            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(244, 247, 250);
            ClientSize = new Size(900, 620);
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimumSize = new Size(916, 659);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Personal Finance Dashboard";

            TableLayoutPanel rootLayout = new TableLayoutPanel
            {
                BackColor = Color.FromArgb(244, 247, 250),
                ColumnCount = 1,
                Dock = DockStyle.Fill,
                Padding = new Padding(16),
                RowCount = 2
            };
            rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            lblMainTitle = new Label
            {
                AutoSize = false,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold, GraphicsUnit.Point),
                ForeColor = Color.FromArgb(31, 45, 61),
                Text = "Personal Finance Dashboard",
                TextAlign = ContentAlignment.MiddleLeft
            };

            tabMain = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point)
            };

            tabFinance = new TabPage
            {
                BackColor = Color.FromArgb(244, 247, 250),
                Padding = new Padding(12),
                Text = "Finance"
            };

            tabDebtTracker = new TabPage
            {
                BackColor = Color.FromArgb(244, 247, 250),
                Padding = new Padding(12),
                Text = "Debt Tracker"
            };

            BuildFinanceTab();
            BuildDebtTrackerTab();

            tabMain.TabPages.Add(tabFinance);
            tabMain.TabPages.Add(tabDebtTracker);

            rootLayout.Controls.Add(lblMainTitle, 0, 0);
            rootLayout.Controls.Add(tabMain, 0, 1);
            Controls.Add(rootLayout);

            ResumeLayout(false);
        }

        private void BuildFinanceTab()
        {
            TableLayoutPanel financeLayout = new TableLayoutPanel
            {
                BackColor = Color.FromArgb(244, 247, 250),
                ColumnCount = 2,
                Dock = DockStyle.Fill,
                RowCount = 2
            };
            financeLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 300F));
            financeLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            financeLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 88F));
            financeLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            TableLayoutPanel summaryLayout = new TableLayoutPanel
            {
                ColumnCount = 3,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, 12),
                RowCount = 1
            };
            summaryLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            summaryLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            summaryLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));

            lblTotalIncomeValue = CreateSummaryCard(summaryLayout, "Total Income", 0);
            lblTotalExpensesValue = CreateSummaryCard(summaryLayout, "Total Expenses", 1);
            lblNetBalanceValue = CreateSummaryCard(summaryLayout, "Net Balance", 2);
            lblTotalIncomeValue.ForeColor = Color.FromArgb(36, 121, 87);
            lblTotalExpensesValue.ForeColor = Color.FromArgb(176, 58, 46);

            ModernCardPanel addTransactionCard = new ModernCardPanel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 12, 0),
                Padding = new Padding(14, 12, 14, 12)
            };

            TableLayoutPanel addTransactionLayout = new TableLayoutPanel
            {
                ColumnCount = 1,
                Dock = DockStyle.Fill,
                RowCount = 14
            };
            addTransactionLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            addTransactionLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            addTransactionLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 21F));
            addTransactionLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            addTransactionLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 21F));
            addTransactionLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            addTransactionLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 21F));
            addTransactionLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            addTransactionLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 21F));
            addTransactionLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            addTransactionLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 21F));
            addTransactionLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            addTransactionLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 10F));
            addTransactionLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            addTransactionLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            Label transactionTitle = CreateSectionTitle("+ Add Transaction");
            txtAmount = CreateTextBox();
            cmbCategory = CreateComboBox();
            cmbCategory.Items.AddRange(new object[] { "Salary", "Freelance", "Food", "Transport", "Utilities", "Other" });
            cmbCategory.SelectedIndex = -1;

            FlowLayoutPanel transactionTypePanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                Margin = new Padding(0, 2, 0, 7),
                WrapContents = false
            };
            rbIncome = CreateRadioButton("Income");
            rbExpense = CreateRadioButton("Expense");
            rbIncome.Checked = true;
            transactionTypePanel.Controls.Add(rbIncome);
            transactionTypePanel.Controls.Add(rbExpense);

            dtpTransactionDate = CreateDatePicker();
            txtNotes = CreateTextBox();
            btnAddTransaction = CreateModernButton("+ Add Transaction", Color.FromArgb(36, 121, 87));
            btnAddTransaction.Click += btnAddTransaction_Click;

            addTransactionLayout.Controls.Add(transactionTitle, 0, 0);
            AddLabelAndControl(addTransactionLayout, "Amount (Tk)", txtAmount, 1);
            AddLabelAndControl(addTransactionLayout, "Category", cmbCategory, 3);
            AddLabelAndControl(addTransactionLayout, "Type", transactionTypePanel, 5);
            AddLabelAndControl(addTransactionLayout, "Date", dtpTransactionDate, 7);
            AddLabelAndControl(addTransactionLayout, "Notes (optional)", txtNotes, 9);
            addTransactionLayout.Controls.Add(btnAddTransaction, 0, 12);
            addTransactionCard.Controls.Add(addTransactionLayout);

            ModernCardPanel transactionsCard = new ModernCardPanel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                Padding = new Padding(14, 12, 14, 12)
            };

            TableLayoutPanel transactionsLayout = new TableLayoutPanel
            {
                ColumnCount = 1,
                Dock = DockStyle.Fill,
                RowCount = 3
            };
            transactionsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            transactionsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            transactionsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));

            dgvTransactions = CreateDataGridView();
            Panel deleteButtonPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(0, 10, 0, 0)
            };
            btnDeleteTransaction = CreateOutlineButton("Delete Selected", Color.FromArgb(176, 58, 46));
            btnDeleteTransaction.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDeleteTransaction.Location = new Point(0, 10);
            btnDeleteTransaction.Size = new Size(142, 34);
            btnDeleteTransaction.Click += btnDeleteTransaction_Click;
            deleteButtonPanel.Controls.Add(btnDeleteTransaction);
            deleteButtonPanel.Resize += (_, _) =>
            {
                btnDeleteTransaction.Left = deleteButtonPanel.ClientSize.Width - btnDeleteTransaction.Width;
            };

            transactionsLayout.Controls.Add(CreateSectionTitle("Transactions"), 0, 0);
            transactionsLayout.Controls.Add(dgvTransactions, 0, 1);
            transactionsLayout.Controls.Add(deleteButtonPanel, 0, 2);
            transactionsCard.Controls.Add(transactionsLayout);

            financeLayout.Controls.Add(summaryLayout, 0, 0);
            financeLayout.SetColumnSpan(summaryLayout, 2);
            financeLayout.Controls.Add(addTransactionCard, 0, 1);
            financeLayout.Controls.Add(transactionsCard, 1, 1);
            tabFinance.Controls.Add(financeLayout);
        }

        private void BuildDebtTrackerTab()
        {
            TableLayoutPanel debtLayout = new TableLayoutPanel
            {
                BackColor = Color.FromArgb(244, 247, 250),
                ColumnCount = 2,
                Dock = DockStyle.Fill,
                RowCount = 2
            };
            debtLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 184F));
            debtLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            debtLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            debtLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 96F));

            ModernCardPanel addDebtCard = new ModernCardPanel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 12, 12),
                Padding = new Padding(12)
            };

            TableLayoutPanel addDebtLayout = new TableLayoutPanel
            {
                ColumnCount = 1,
                Dock = DockStyle.Fill,
                RowCount = 14
            };
            addDebtLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            addDebtLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            AddFieldRows(addDebtLayout, 5);
            addDebtLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 8F));
            addDebtLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            addDebtLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            txtDebtName = CreateTextBox();
            txtDebtAmount = CreateTextBox();
            txtInterestRate = CreateTextBox();
            dtpDebtDueDate = CreateDatePicker();
            cmbDebtType = CreateComboBox();
            cmbDebtType.Items.AddRange(new object[] { "I Owe", "Owed to Me" });
            cmbDebtType.SelectedIndex = -1;

            btnAddDebt = CreateModernButton("Add Debt", Color.FromArgb(43, 103, 179));
            btnAddDebt.Click += btnAddDebt_Click;

            addDebtLayout.Controls.Add(CreateSectionTitle("Add Debt Record"), 0, 0);
            AddLabelAndControl(addDebtLayout, "Creditor / Debtor Name", txtDebtName, 1);
            AddLabelAndControl(addDebtLayout, "Total Amount (Tk)", txtDebtAmount, 3);
            AddLabelAndControl(addDebtLayout, "Interest Rate (%)", txtInterestRate, 5);
            AddLabelAndControl(addDebtLayout, "Due Date", dtpDebtDueDate, 7);
            AddLabelAndControl(addDebtLayout, "Debt Type", cmbDebtType, 9);
            addDebtLayout.Controls.Add(btnAddDebt, 0, 12);
            addDebtCard.Controls.Add(addDebtLayout);

            ModernCardPanel debtsCard = new ModernCardPanel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, 12),
                Padding = new Padding(12)
            };

            TableLayoutPanel debtsCardLayout = new TableLayoutPanel
            {
                ColumnCount = 1,
                Dock = DockStyle.Fill,
                RowCount = 2
            };
            debtsCardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            debtsCardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            TableLayoutPanel debtHeaderLayout = new TableLayoutPanel
            {
                ColumnCount = 3,
                Dock = DockStyle.Fill,
                RowCount = 1
            };
            debtHeaderLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            debtHeaderLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 126F));
            debtHeaderLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 86F));

            btnMakePayment = CreateModernButton("Make Payment", Color.FromArgb(36, 121, 87));
            btnMakePayment.Margin = new Padding(0, 0, 8, 6);
            btnMakePayment.Click += btnMakePayment_Click;
            btnDeleteDebt = CreateModernButton("Delete", Color.FromArgb(176, 58, 46));
            btnDeleteDebt.Margin = new Padding(0, 0, 0, 6);
            btnDeleteDebt.Click += btnDeleteDebt_Click;

            debtHeaderLayout.Controls.Add(CreateSectionTitle("Debt Records"), 0, 0);
            debtHeaderLayout.Controls.Add(btnMakePayment, 1, 0);
            debtHeaderLayout.Controls.Add(btnDeleteDebt, 2, 0);

            dgvDebts = CreateDataGridView();

            debtsCardLayout.Controls.Add(debtHeaderLayout, 0, 0);
            debtsCardLayout.Controls.Add(dgvDebts, 0, 1);
            debtsCard.Controls.Add(debtsCardLayout);

            TableLayoutPanel debtSummaryLayout = new TableLayoutPanel
            {
                BackColor = Color.FromArgb(244, 247, 250),
                ColumnCount = 3,
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                Padding = new Padding(0, 4, 0, 0),
                RowCount = 1
            };
            debtSummaryLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            debtSummaryLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            debtSummaryLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));

            lblTotalDebtOutstanding = CreateSummaryCard(debtSummaryLayout, "Total Debt Outstanding", 0);
            lblTotalOwedToMe = CreateSummaryCard(debtSummaryLayout, "Total Owed to Me", 1);
            lblNetDebtPosition = CreateSummaryCard(debtSummaryLayout, "Net Debt Position", 2);

            debtLayout.Controls.Add(addDebtCard, 0, 0);
            debtLayout.Controls.Add(debtsCard, 1, 0);
            debtLayout.Controls.Add(debtSummaryLayout, 0, 1);
            debtLayout.SetColumnSpan(debtSummaryLayout, 2);
            tabDebtTracker.Controls.Add(debtLayout);
        }

        private Label CreateSummaryCard(TableLayoutPanel parent, string title, int column)
        {
            ModernCardPanel card = new ModernCardPanel
            {
                Dock = DockStyle.Fill,
                Margin = column == 2 ? new Padding(0) : new Padding(0, 0, 12, 0),
                Padding = new Padding(14, 10, 14, 10)
            };

            TableLayoutPanel cardLayout = new TableLayoutPanel
            {
                ColumnCount = 1,
                Dock = DockStyle.Fill,
                RowCount = 2
            };
            cardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
            cardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));

            Label titleLabel = new Label
            {
                AutoSize = false,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point),
                ForeColor = Color.FromArgb(96, 111, 127),
                Text = title,
                TextAlign = ContentAlignment.BottomLeft
            };

            Label valueLabel = new Label
            {
                AutoSize = false,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold, GraphicsUnit.Point),
                ForeColor = Color.FromArgb(31, 45, 61),
                Text = "Tk 0.00",
                TextAlign = ContentAlignment.TopLeft
            };

            cardLayout.Controls.Add(titleLabel, 0, 0);
            cardLayout.Controls.Add(valueLabel, 0, 1);
            card.Controls.Add(cardLayout);
            parent.Controls.Add(card, column, 0);

            return valueLabel;
        }

        private static Label CreateSectionTitle(string text)
        {
            return new Label
            {
                AutoSize = false,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point),
                ForeColor = Color.FromArgb(31, 45, 61),
                Text = text,
                TextAlign = ContentAlignment.MiddleLeft
            };
        }

        private static Label CreateFieldLabel(string text)
        {
            return new Label
            {
                AutoSize = false,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point),
                ForeColor = Color.FromArgb(78, 92, 108),
                Text = text,
                TextAlign = ContentAlignment.BottomLeft
            };
        }

        private static TextBox CreateTextBox()
        {
            return new TextBox
            {
                BorderStyle = BorderStyle.FixedSingle,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point),
                Margin = new Padding(0, 2, 0, 7)
            };
        }

        private static ComboBox CreateComboBox()
        {
            return new ComboBox
            {
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point),
                Margin = new Padding(0, 2, 0, 7)
            };
        }

        private static RadioButton CreateRadioButton(string text)
        {
            return new RadioButton
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point),
                ForeColor = Color.FromArgb(31, 45, 61),
                Margin = new Padding(0, 2, 18, 0),
                Text = text,
                UseVisualStyleBackColor = true
            };
        }

        private static DateTimePicker CreateDatePicker()
        {
            return new DateTimePicker
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point),
                Format = DateTimePickerFormat.Short,
                Margin = new Padding(0, 2, 0, 7)
            };
        }

        private static Button CreateModernButton(string text, Color backColor)
        {
            Button button = new Button
            {
                BackColor = backColor,
                Cursor = Cursors.Hand,
                Dock = DockStyle.Fill,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point),
                ForeColor = Color.White,
                Margin = new Padding(0, 4, 0, 4),
                Text = text,
                UseVisualStyleBackColor = false
            };

            button.FlatAppearance.BorderSize = 0;
            return button;
        }

        private static Button CreateOutlineButton(string text, Color accentColor)
        {
            Button button = new Button
            {
                BackColor = Color.White,
                Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point),
                ForeColor = accentColor,
                Text = text,
                UseVisualStyleBackColor = false
            };

            button.FlatAppearance.BorderColor = Color.FromArgb(231, 140, 140);
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 235, 235);
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 245, 245);
            return button;
        }

        private static DataGridView CreateDataGridView()
        {
            DataGridView grid = new DataGridView
            {
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                Dock = DockStyle.Fill,
                EnableHeadersVisualStyles = false,
                GridColor = Color.FromArgb(232, 237, 243),
                MultiSelect = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                RowTemplate = { Height = 30 },
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };

            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(231, 238, 247);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(31, 45, 61);
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            grid.ColumnHeadersHeight = 34;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            grid.DefaultCellStyle.ForeColor = Color.FromArgb(31, 45, 61);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(198, 218, 242);
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(31, 45, 61);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 252, 255);

            return grid;
        }

        private static void AddFieldRows(TableLayoutPanel layout, int fieldCount)
        {
            for (int i = 0; i < fieldCount; i++)
            {
                layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 21F));
                layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            }
        }

        private static void AddLabelAndControl(TableLayoutPanel layout, string labelText, Control control, int labelRow)
        {
            layout.Controls.Add(CreateFieldLabel(labelText), 0, labelRow);
            layout.Controls.Add(control, 0, labelRow + 1);
        }
    }
}
