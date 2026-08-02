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

        // Finance tab - summary cards
        private ModernCardPanel cardIncome = null!;
        private Label lblIncomeTitle = null!;
        private Label lblTotalIncomeValue = null!;
        private ModernCardPanel cardExpenses = null!;
        private Label lblExpensesTitle = null!;
        private Label lblTotalExpensesValue = null!;
        private ModernCardPanel cardNetBalance = null!;
        private Label lblNetBalanceTitle = null!;
        private Label lblNetBalanceValue = null!;

        // Finance tab - add transaction card
        private ModernCardPanel addTransactionCard = null!;
        private Label lblAddTransactionTitle = null!;
        private Label lblAmount = null!;
        private TextBox txtAmount = null!;
        private Label lblCategory = null!;
        private ComboBox cmbCategory = null!;
        private Label lblType = null!;
        private RadioButton rbIncome = null!;
        private RadioButton rbExpense = null!;
        private Label lblDate = null!;
        private DateTimePicker dtpTransactionDate = null!;
        private Label lblNotes = null!;
        private TextBox txtNotes = null!;
        private Button btnAddTransaction = null!;

        // Finance tab - transactions card
        private ModernCardPanel transactionsCard = null!;
        private Label lblTransactionsTitle = null!;
        private DataGridView dgvTransactions = null!;
        private Button btnDeleteTransaction = null!;

        // Debt tab - add debt card
        private ModernCardPanel addDebtCard = null!;
        private Label lblAddDebtTitle = null!;
        private Label lblDebtName = null!;
        private TextBox txtDebtName = null!;
        private Label lblDebtAmount = null!;
        private TextBox txtDebtAmount = null!;
        private Label lblInterestRate = null!;
        private TextBox txtInterestRate = null!;
        private Label lblDueDate = null!;
        private DateTimePicker dtpDebtDueDate = null!;
        private Label lblDebtType = null!;
        private ComboBox cmbDebtType = null!;
        private Button btnAddDebt = null!;

        // Debt tab - debt records card
        private ModernCardPanel debtsCard = null!;
        private Label lblDebtRecordsTitle = null!;
        private Button btnMakePayment = null!;
        private Button btnDeleteDebt = null!;
        private DataGridView dgvDebts = null!;

        // Debt tab - summary cards
        private ModernCardPanel cardDebtOutstanding = null!;
        private Label lblDebtOutstandingTitle = null!;
        private Label lblTotalDebtOutstanding = null!;
        private ModernCardPanel cardOwedToMe = null!;
        private Label lblOwedToMeTitle = null!;
        private Label lblTotalOwedToMe = null!;
        private ModernCardPanel cardNetDebt = null!;
        private Label lblNetDebtTitle = null!;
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            lblMainTitle = new Label();
            tabMain = new TabControl();
            tabFinance = new TabPage();
            cardIncome = new ModernCardPanel();
            lblIncomeTitle = new Label();
            lblTotalIncomeValue = new Label();
            cardExpenses = new ModernCardPanel();
            lblExpensesTitle = new Label();
            lblTotalExpensesValue = new Label();
            cardNetBalance = new ModernCardPanel();
            lblNetBalanceTitle = new Label();
            lblNetBalanceValue = new Label();
            addTransactionCard = new ModernCardPanel();
            lblAddTransactionTitle = new Label();
            lblAmount = new Label();
            txtAmount = new TextBox();
            lblCategory = new Label();
            cmbCategory = new ComboBox();
            lblType = new Label();
            rbIncome = new RadioButton();
            rbExpense = new RadioButton();
            lblDate = new Label();
            dtpTransactionDate = new DateTimePicker();
            lblNotes = new Label();
            txtNotes = new TextBox();
            btnAddTransaction = new Button();
            transactionsCard = new ModernCardPanel();
            lblTransactionsTitle = new Label();
            dgvTransactions = new DataGridView();
            btnDeleteTransaction = new Button();
            tabDebtTracker = new TabPage();
            addDebtCard = new ModernCardPanel();
            lblAddDebtTitle = new Label();
            lblDebtName = new Label();
            txtDebtName = new TextBox();
            lblDebtAmount = new Label();
            txtDebtAmount = new TextBox();
            lblInterestRate = new Label();
            txtInterestRate = new TextBox();
            lblDueDate = new Label();
            dtpDebtDueDate = new DateTimePicker();
            lblDebtType = new Label();
            cmbDebtType = new ComboBox();
            btnAddDebt = new Button();
            debtsCard = new ModernCardPanel();
            lblDebtRecordsTitle = new Label();
            btnMakePayment = new Button();
            btnDeleteDebt = new Button();
            dgvDebts = new DataGridView();
            cardDebtOutstanding = new ModernCardPanel();
            lblDebtOutstandingTitle = new Label();
            lblTotalDebtOutstanding = new Label();
            cardOwedToMe = new ModernCardPanel();
            lblOwedToMeTitle = new Label();
            lblTotalOwedToMe = new Label();
            cardNetDebt = new ModernCardPanel();
            lblNetDebtTitle = new Label();
            lblNetDebtPosition = new Label();
            tabMain.SuspendLayout();
            tabFinance.SuspendLayout();
            cardIncome.SuspendLayout();
            cardExpenses.SuspendLayout();
            cardNetBalance.SuspendLayout();
            addTransactionCard.SuspendLayout();
            transactionsCard.SuspendLayout();
            ((ISupportInitialize)dgvTransactions).BeginInit();
            tabDebtTracker.SuspendLayout();
            addDebtCard.SuspendLayout();
            debtsCard.SuspendLayout();
            ((ISupportInitialize)dgvDebts).BeginInit();
            cardDebtOutstanding.SuspendLayout();
            cardOwedToMe.SuspendLayout();
            cardNetDebt.SuspendLayout();
            SuspendLayout();
            // 
            // lblMainTitle
            // 
            lblMainTitle.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold);
            lblMainTitle.ForeColor = Color.FromArgb(31, 45, 61);
            lblMainTitle.Location = new Point(16, 12);
            lblMainTitle.Name = "lblMainTitle";
            lblMainTitle.Size = new Size(860, 32);
            lblMainTitle.TabIndex = 1;
            lblMainTitle.Text = "Personal Finance Dashboard";
            lblMainTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tabMain
            // 
            tabMain.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabMain.Controls.Add(tabFinance);
            tabMain.Controls.Add(tabDebtTracker);
            tabMain.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            tabMain.Location = new Point(16, 54);
            tabMain.Name = "tabMain";
            tabMain.SelectedIndex = 0;
            tabMain.Size = new Size(860, 550);
            tabMain.TabIndex = 0;
            // 
            // tabFinance
            // 
            tabFinance.BackColor = Color.FromArgb(244, 247, 250);
            tabFinance.Controls.Add(cardIncome);
            tabFinance.Controls.Add(cardExpenses);
            tabFinance.Controls.Add(cardNetBalance);
            tabFinance.Controls.Add(addTransactionCard);
            tabFinance.Controls.Add(transactionsCard);
            tabFinance.Location = new Point(4, 26);
            tabFinance.Name = "tabFinance";
            tabFinance.Size = new Size(852, 520);
            tabFinance.TabIndex = 0;
            tabFinance.Text = "Finance";
            // 
            // cardIncome
            // 
            cardIncome.BackColor = Color.White;
            cardIncome.Controls.Add(lblIncomeTitle);
            cardIncome.Controls.Add(lblTotalIncomeValue);
            cardIncome.Location = new Point(12, 12);
            cardIncome.Margin = new Padding(0);
            cardIncome.Name = "cardIncome";
            cardIncome.Padding = new Padding(14);
            cardIncome.Size = new Size(270, 70);
            cardIncome.TabIndex = 0;
            // 
            // lblIncomeTitle
            // 
            lblIncomeTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblIncomeTitle.ForeColor = Color.FromArgb(96, 111, 127);
            lblIncomeTitle.Location = new Point(14, 8);
            lblIncomeTitle.Name = "lblIncomeTitle";
            lblIncomeTitle.Size = new Size(240, 20);
            lblIncomeTitle.TabIndex = 0;
            lblIncomeTitle.Text = "Total Income";
            // 
            // lblTotalIncomeValue
            // 
            lblTotalIncomeValue.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
            lblTotalIncomeValue.ForeColor = Color.FromArgb(36, 121, 87);
            lblTotalIncomeValue.Location = new Point(14, 30);
            lblTotalIncomeValue.Name = "lblTotalIncomeValue";
            lblTotalIncomeValue.Size = new Size(240, 32);
            lblTotalIncomeValue.TabIndex = 1;
            lblTotalIncomeValue.Text = "Tk 0.00";
            // 
            // cardExpenses
            // 
            cardExpenses.BackColor = Color.White;
            cardExpenses.Controls.Add(lblExpensesTitle);
            cardExpenses.Controls.Add(lblTotalExpensesValue);
            cardExpenses.Location = new Point(294, 12);
            cardExpenses.Margin = new Padding(0);
            cardExpenses.Name = "cardExpenses";
            cardExpenses.Padding = new Padding(14);
            cardExpenses.Size = new Size(270, 70);
            cardExpenses.TabIndex = 1;
            // 
            // lblExpensesTitle
            // 
            lblExpensesTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblExpensesTitle.ForeColor = Color.FromArgb(96, 111, 127);
            lblExpensesTitle.Location = new Point(14, 8);
            lblExpensesTitle.Name = "lblExpensesTitle";
            lblExpensesTitle.Size = new Size(240, 20);
            lblExpensesTitle.TabIndex = 0;
            lblExpensesTitle.Text = "Total Expenses";
            // 
            // lblTotalExpensesValue
            // 
            lblTotalExpensesValue.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
            lblTotalExpensesValue.ForeColor = Color.FromArgb(176, 58, 46);
            lblTotalExpensesValue.Location = new Point(14, 30);
            lblTotalExpensesValue.Name = "lblTotalExpensesValue";
            lblTotalExpensesValue.Size = new Size(240, 32);
            lblTotalExpensesValue.TabIndex = 1;
            lblTotalExpensesValue.Text = "Tk 0.00";
            // 
            // cardNetBalance
            // 
            cardNetBalance.BackColor = Color.White;
            cardNetBalance.Controls.Add(lblNetBalanceTitle);
            cardNetBalance.Controls.Add(lblNetBalanceValue);
            cardNetBalance.Location = new Point(576, 12);
            cardNetBalance.Margin = new Padding(0);
            cardNetBalance.Name = "cardNetBalance";
            cardNetBalance.Padding = new Padding(14);
            cardNetBalance.Size = new Size(270, 70);
            cardNetBalance.TabIndex = 2;
            // 
            // lblNetBalanceTitle
            // 
            lblNetBalanceTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblNetBalanceTitle.ForeColor = Color.FromArgb(96, 111, 127);
            lblNetBalanceTitle.Location = new Point(14, 8);
            lblNetBalanceTitle.Name = "lblNetBalanceTitle";
            lblNetBalanceTitle.Size = new Size(240, 20);
            lblNetBalanceTitle.TabIndex = 0;
            lblNetBalanceTitle.Text = "Net Balance";
            // 
            // lblNetBalanceValue
            // 
            lblNetBalanceValue.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
            lblNetBalanceValue.ForeColor = Color.FromArgb(31, 45, 61);
            lblNetBalanceValue.Location = new Point(14, 30);
            lblNetBalanceValue.Name = "lblNetBalanceValue";
            lblNetBalanceValue.Size = new Size(240, 32);
            lblNetBalanceValue.TabIndex = 1;
            lblNetBalanceValue.Text = "Tk 0.00";
            // 
            // addTransactionCard
            // 
            addTransactionCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            addTransactionCard.BackColor = Color.White;
            addTransactionCard.Controls.Add(lblAddTransactionTitle);
            addTransactionCard.Controls.Add(lblAmount);
            addTransactionCard.Controls.Add(txtAmount);
            addTransactionCard.Controls.Add(lblCategory);
            addTransactionCard.Controls.Add(cmbCategory);
            addTransactionCard.Controls.Add(lblType);
            addTransactionCard.Controls.Add(rbIncome);
            addTransactionCard.Controls.Add(rbExpense);
            addTransactionCard.Controls.Add(lblDate);
            addTransactionCard.Controls.Add(dtpTransactionDate);
            addTransactionCard.Controls.Add(lblNotes);
            addTransactionCard.Controls.Add(txtNotes);
            addTransactionCard.Controls.Add(btnAddTransaction);
            addTransactionCard.Location = new Point(12, 94);
            addTransactionCard.Margin = new Padding(0);
            addTransactionCard.Name = "addTransactionCard";
            addTransactionCard.Padding = new Padding(14);
            addTransactionCard.Size = new Size(280, 406);
            addTransactionCard.TabIndex = 3;
            // 
            // lblAddTransactionTitle
            // 
            lblAddTransactionTitle.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblAddTransactionTitle.ForeColor = Color.FromArgb(31, 45, 61);
            lblAddTransactionTitle.Location = new Point(14, 12);
            lblAddTransactionTitle.Name = "lblAddTransactionTitle";
            lblAddTransactionTitle.Size = new Size(250, 26);
            lblAddTransactionTitle.TabIndex = 0;
            lblAddTransactionTitle.Text = "+ Add Transaction";
            // 
            // lblAmount
            // 
            lblAmount.ForeColor = Color.FromArgb(78, 92, 108);
            lblAmount.Location = new Point(14, 50);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new Size(250, 16);
            lblAmount.TabIndex = 1;
            lblAmount.Text = "Amount (Tk)";
            // 
            // txtAmount
            // 
            txtAmount.BorderStyle = BorderStyle.FixedSingle;
            txtAmount.Location = new Point(14, 68);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(250, 24);
            txtAmount.TabIndex = 2;
            // 
            // lblCategory
            // 
            lblCategory.ForeColor = Color.FromArgb(78, 92, 108);
            lblCategory.Location = new Point(14, 102);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(250, 16);
            lblCategory.TabIndex = 3;
            lblCategory.Text = "Category";
            // 
            // cmbCategory
            // 
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.Items.AddRange(new object[] { "Salary", "Freelance", "Food", "Transport", "Utilities", "Other" });
            cmbCategory.Location = new Point(14, 120);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(250, 25);
            cmbCategory.TabIndex = 4;
            // 
            // lblType
            // 
            lblType.ForeColor = Color.FromArgb(78, 92, 108);
            lblType.Location = new Point(14, 154);
            lblType.Name = "lblType";
            lblType.Size = new Size(250, 16);
            lblType.TabIndex = 5;
            lblType.Text = "Type";
            // 
            // rbIncome
            // 
            rbIncome.Checked = true;
            rbIncome.Location = new Point(14, 172);
            rbIncome.Name = "rbIncome";
            rbIncome.Size = new Size(80, 20);
            rbIncome.TabIndex = 6;
            rbIncome.TabStop = true;
            rbIncome.Text = "Income";
            rbIncome.UseVisualStyleBackColor = true;
            // 
            // rbExpense
            // 
            rbExpense.Location = new Point(100, 172);
            rbExpense.Name = "rbExpense";
            rbExpense.Size = new Size(90, 20);
            rbExpense.TabIndex = 7;
            rbExpense.Text = "Expense";
            rbExpense.UseVisualStyleBackColor = true;
            // 
            // lblDate
            // 
            lblDate.ForeColor = Color.FromArgb(78, 92, 108);
            lblDate.Location = new Point(14, 200);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(250, 16);
            lblDate.TabIndex = 8;
            lblDate.Text = "Date";
            // 
            // dtpTransactionDate
            // 
            dtpTransactionDate.Format = DateTimePickerFormat.Short;
            dtpTransactionDate.Location = new Point(14, 218);
            dtpTransactionDate.Name = "dtpTransactionDate";
            dtpTransactionDate.Size = new Size(250, 24);
            dtpTransactionDate.TabIndex = 9;
            // 
            // lblNotes
            // 
            lblNotes.ForeColor = Color.FromArgb(78, 92, 108);
            lblNotes.Location = new Point(14, 252);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(250, 16);
            lblNotes.TabIndex = 10;
            lblNotes.Text = "Notes (optional)";
            // 
            // txtNotes
            // 
            txtNotes.BorderStyle = BorderStyle.FixedSingle;
            txtNotes.Location = new Point(14, 270);
            txtNotes.Multiline = true;
            txtNotes.Name = "txtNotes";
            txtNotes.Size = new Size(250, 50);
            txtNotes.TabIndex = 11;
            // 
            // btnAddTransaction
            // 
            btnAddTransaction.BackColor = Color.FromArgb(36, 121, 87);
            btnAddTransaction.Cursor = Cursors.Hand;
            btnAddTransaction.FlatAppearance.BorderSize = 0;
            btnAddTransaction.FlatStyle = FlatStyle.Flat;
            btnAddTransaction.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnAddTransaction.ForeColor = Color.White;
            btnAddTransaction.Location = new Point(14, 332);
            btnAddTransaction.Name = "btnAddTransaction";
            btnAddTransaction.Size = new Size(250, 38);
            btnAddTransaction.TabIndex = 12;
            btnAddTransaction.Text = "+ Add Transaction";
            btnAddTransaction.UseVisualStyleBackColor = false;
            btnAddTransaction.Click += btnAddTransaction_Click;
            // 
            // transactionsCard
            // 
            transactionsCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            transactionsCard.BackColor = Color.White;
            transactionsCard.Controls.Add(lblTransactionsTitle);
            transactionsCard.Controls.Add(dgvTransactions);
            transactionsCard.Controls.Add(btnDeleteTransaction);
            transactionsCard.Location = new Point(300, 94);
            transactionsCard.Margin = new Padding(0);
            transactionsCard.Name = "transactionsCard";
            transactionsCard.Padding = new Padding(14);
            transactionsCard.Size = new Size(548, 406);
            transactionsCard.TabIndex = 4;
            // 
            // lblTransactionsTitle
            // 
            lblTransactionsTitle.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblTransactionsTitle.ForeColor = Color.FromArgb(31, 45, 61);
            lblTransactionsTitle.Location = new Point(14, 12);
            lblTransactionsTitle.Name = "lblTransactionsTitle";
            lblTransactionsTitle.Size = new Size(200, 26);
            lblTransactionsTitle.TabIndex = 0;
            lblTransactionsTitle.Text = "Transactions";
            // 
            // dgvTransactions
            // 
            dgvTransactions.AllowUserToAddRows = false;
            dgvTransactions.AllowUserToDeleteRows = false;
            dgvTransactions.AllowUserToResizeRows = false;
            dgvTransactions.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvTransactions.BackgroundColor = Color.White;
            dgvTransactions.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(231, 238, 247);
            dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(31, 45, 61);
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvTransactions.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvTransactions.GridColor = Color.FromArgb(232, 237, 243);
            dgvTransactions.Location = new Point(14, 46);
            dgvTransactions.MultiSelect = false;
            dgvTransactions.Name = "dgvTransactions";
            dgvTransactions.ReadOnly = true;
            dgvTransactions.RowHeadersVisible = false;
            dgvTransactions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTransactions.Size = new Size(520, 306);
            dgvTransactions.TabIndex = 1;
            // 
            // btnDeleteTransaction
            // 
            btnDeleteTransaction.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDeleteTransaction.BackColor = Color.White;
            btnDeleteTransaction.Cursor = Cursors.Hand;
            btnDeleteTransaction.FlatAppearance.BorderColor = Color.FromArgb(231, 140, 140);
            btnDeleteTransaction.FlatStyle = FlatStyle.Flat;
            btnDeleteTransaction.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnDeleteTransaction.ForeColor = Color.FromArgb(176, 58, 46);
            btnDeleteTransaction.Location = new Point(394, 364);
            btnDeleteTransaction.Name = "btnDeleteTransaction";
            btnDeleteTransaction.Size = new Size(140, 32);
            btnDeleteTransaction.TabIndex = 2;
            btnDeleteTransaction.Text = "Delete Selected";
            btnDeleteTransaction.UseVisualStyleBackColor = false;
            btnDeleteTransaction.Click += btnDeleteTransaction_Click;
            // 
            // tabDebtTracker
            // 
            tabDebtTracker.BackColor = Color.FromArgb(244, 247, 250);
            tabDebtTracker.Controls.Add(addDebtCard);
            tabDebtTracker.Controls.Add(debtsCard);
            tabDebtTracker.Controls.Add(cardDebtOutstanding);
            tabDebtTracker.Controls.Add(cardOwedToMe);
            tabDebtTracker.Controls.Add(cardNetDebt);
            tabDebtTracker.Location = new Point(4, 26);
            tabDebtTracker.Name = "tabDebtTracker";
            tabDebtTracker.Size = new Size(852, 520);
            tabDebtTracker.TabIndex = 1;
            tabDebtTracker.Text = "Debt Tracker";
            // 
            // addDebtCard
            // 
            addDebtCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            addDebtCard.BackColor = Color.White;
            addDebtCard.Controls.Add(lblAddDebtTitle);
            addDebtCard.Controls.Add(lblDebtName);
            addDebtCard.Controls.Add(txtDebtName);
            addDebtCard.Controls.Add(lblDebtAmount);
            addDebtCard.Controls.Add(txtDebtAmount);
            addDebtCard.Controls.Add(lblInterestRate);
            addDebtCard.Controls.Add(txtInterestRate);
            addDebtCard.Controls.Add(lblDueDate);
            addDebtCard.Controls.Add(dtpDebtDueDate);
            addDebtCard.Controls.Add(lblDebtType);
            addDebtCard.Controls.Add(cmbDebtType);
            addDebtCard.Controls.Add(btnAddDebt);
            addDebtCard.Location = new Point(12, 12);
            addDebtCard.Margin = new Padding(0);
            addDebtCard.Name = "addDebtCard";
            addDebtCard.Padding = new Padding(14);
            addDebtCard.Size = new Size(200, 396);
            addDebtCard.TabIndex = 0;
            // 
            // lblAddDebtTitle
            // 
            lblAddDebtTitle.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblAddDebtTitle.ForeColor = Color.FromArgb(31, 45, 61);
            lblAddDebtTitle.Location = new Point(10, 12);
            lblAddDebtTitle.Name = "lblAddDebtTitle";
            lblAddDebtTitle.Size = new Size(180, 26);
            lblAddDebtTitle.TabIndex = 0;
            lblAddDebtTitle.Text = "Add Debt Record";
            // 
            // lblDebtName
            // 
            lblDebtName.ForeColor = Color.FromArgb(78, 92, 108);
            lblDebtName.Location = new Point(10, 50);
            lblDebtName.Name = "lblDebtName";
            lblDebtName.Size = new Size(180, 16);
            lblDebtName.TabIndex = 1;
            lblDebtName.Text = "Creditor / Debtor Name";
            // 
            // txtDebtName
            // 
            txtDebtName.BorderStyle = BorderStyle.FixedSingle;
            txtDebtName.Location = new Point(10, 68);
            txtDebtName.Name = "txtDebtName";
            txtDebtName.Size = new Size(180, 24);
            txtDebtName.TabIndex = 2;
            // 
            // lblDebtAmount
            // 
            lblDebtAmount.ForeColor = Color.FromArgb(78, 92, 108);
            lblDebtAmount.Location = new Point(10, 102);
            lblDebtAmount.Name = "lblDebtAmount";
            lblDebtAmount.Size = new Size(180, 16);
            lblDebtAmount.TabIndex = 3;
            lblDebtAmount.Text = "Total Amount (Tk)";
            // 
            // txtDebtAmount
            // 
            txtDebtAmount.BorderStyle = BorderStyle.FixedSingle;
            txtDebtAmount.Location = new Point(10, 120);
            txtDebtAmount.Name = "txtDebtAmount";
            txtDebtAmount.Size = new Size(180, 24);
            txtDebtAmount.TabIndex = 4;
            // 
            // lblInterestRate
            // 
            lblInterestRate.ForeColor = Color.FromArgb(78, 92, 108);
            lblInterestRate.Location = new Point(10, 154);
            lblInterestRate.Name = "lblInterestRate";
            lblInterestRate.Size = new Size(180, 16);
            lblInterestRate.TabIndex = 5;
            lblInterestRate.Text = "Interest Rate (%)";
            // 
            // txtInterestRate
            // 
            txtInterestRate.BorderStyle = BorderStyle.FixedSingle;
            txtInterestRate.Location = new Point(10, 172);
            txtInterestRate.Name = "txtInterestRate";
            txtInterestRate.Size = new Size(180, 24);
            txtInterestRate.TabIndex = 6;
            // 
            // lblDueDate
            // 
            lblDueDate.ForeColor = Color.FromArgb(78, 92, 108);
            lblDueDate.Location = new Point(10, 206);
            lblDueDate.Name = "lblDueDate";
            lblDueDate.Size = new Size(180, 16);
            lblDueDate.TabIndex = 7;
            lblDueDate.Text = "Due Date";
            // 
            // dtpDebtDueDate
            // 
            dtpDebtDueDate.Format = DateTimePickerFormat.Short;
            dtpDebtDueDate.Location = new Point(10, 224);
            dtpDebtDueDate.Name = "dtpDebtDueDate";
            dtpDebtDueDate.Size = new Size(180, 24);
            dtpDebtDueDate.TabIndex = 8;
            // 
            // lblDebtType
            // 
            lblDebtType.ForeColor = Color.FromArgb(78, 92, 108);
            lblDebtType.Location = new Point(10, 258);
            lblDebtType.Name = "lblDebtType";
            lblDebtType.Size = new Size(180, 16);
            lblDebtType.TabIndex = 9;
            lblDebtType.Text = "Debt Type";
            // 
            // cmbDebtType
            // 
            cmbDebtType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDebtType.Items.AddRange(new object[] { "I Owe", "Owed to Me" });
            cmbDebtType.Location = new Point(10, 276);
            cmbDebtType.Name = "cmbDebtType";
            cmbDebtType.Size = new Size(180, 25);
            cmbDebtType.TabIndex = 10;
            // 
            // btnAddDebt
            // 
            btnAddDebt.BackColor = Color.FromArgb(43, 103, 179);
            btnAddDebt.Cursor = Cursors.Hand;
            btnAddDebt.FlatAppearance.BorderSize = 0;
            btnAddDebt.FlatStyle = FlatStyle.Flat;
            btnAddDebt.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnAddDebt.ForeColor = Color.White;
            btnAddDebt.Location = new Point(10, 318);
            btnAddDebt.Name = "btnAddDebt";
            btnAddDebt.Size = new Size(180, 38);
            btnAddDebt.TabIndex = 11;
            btnAddDebt.Text = "Add Debt";
            btnAddDebt.UseVisualStyleBackColor = false;
            btnAddDebt.Click += btnAddDebt_Click;
            // 
            // debtsCard
            // 
            debtsCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            debtsCard.BackColor = Color.White;
            debtsCard.Controls.Add(lblDebtRecordsTitle);
            debtsCard.Controls.Add(btnMakePayment);
            debtsCard.Controls.Add(btnDeleteDebt);
            debtsCard.Controls.Add(dgvDebts);
            debtsCard.Location = new Point(220, 12);
            debtsCard.Margin = new Padding(0);
            debtsCard.Name = "debtsCard";
            debtsCard.Padding = new Padding(14);
            debtsCard.Size = new Size(628, 396);
            debtsCard.TabIndex = 1;
            // 
            // lblDebtRecordsTitle
            // 
            lblDebtRecordsTitle.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblDebtRecordsTitle.ForeColor = Color.FromArgb(31, 45, 61);
            lblDebtRecordsTitle.Location = new Point(14, 14);
            lblDebtRecordsTitle.Name = "lblDebtRecordsTitle";
            lblDebtRecordsTitle.Size = new Size(220, 26);
            lblDebtRecordsTitle.TabIndex = 0;
            lblDebtRecordsTitle.Text = "Debt Records";
            // 
            // btnMakePayment
            // 
            btnMakePayment.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnMakePayment.BackColor = Color.Green;
            btnMakePayment.Cursor = Cursors.Hand;
            btnMakePayment.FlatAppearance.BorderSize = 0;
            btnMakePayment.FlatStyle = FlatStyle.Flat;
            btnMakePayment.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnMakePayment.ForeColor = Color.White;
            btnMakePayment.Location = new Point(370, 14);
            btnMakePayment.Name = "btnMakePayment";
            btnMakePayment.Size = new Size(122, 30);
            btnMakePayment.TabIndex = 1;
            btnMakePayment.Text = "Make Payment";
            btnMakePayment.UseVisualStyleBackColor = false;
            btnMakePayment.Click += btnMakePayment_Click;
            // 
            // btnDeleteDebt
            // 
            btnDeleteDebt.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDeleteDebt.BackColor = Color.FromArgb(176, 58, 46);
            btnDeleteDebt.Cursor = Cursors.Hand;
            btnDeleteDebt.FlatAppearance.BorderSize = 0;
            btnDeleteDebt.FlatStyle = FlatStyle.Flat;
            btnDeleteDebt.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnDeleteDebt.ForeColor = Color.White;
            btnDeleteDebt.Location = new Point(498, 14);
            btnDeleteDebt.Name = "btnDeleteDebt";
            btnDeleteDebt.Size = new Size(94, 30);
            btnDeleteDebt.TabIndex = 2;
            btnDeleteDebt.Text = "Delete";
            btnDeleteDebt.UseVisualStyleBackColor = false;
            btnDeleteDebt.Click += btnDeleteDebt_Click;
            // 
            // dgvDebts
            // 
            dgvDebts.AllowUserToAddRows = false;
            dgvDebts.AllowUserToDeleteRows = false;
            dgvDebts.AllowUserToResizeRows = false;
            dgvDebts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvDebts.BackgroundColor = Color.White;
            dgvDebts.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(231, 238, 247);
            dataGridViewCellStyle2.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(31, 45, 61);
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvDebts.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvDebts.GridColor = Color.FromArgb(232, 237, 243);
            dgvDebts.Location = new Point(14, 54);
            dgvDebts.MultiSelect = false;
            dgvDebts.Name = "dgvDebts";
            dgvDebts.ReadOnly = true;
            dgvDebts.RowHeadersVisible = false;
            dgvDebts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDebts.Size = new Size(600, 310);
            dgvDebts.TabIndex = 3;
            // 
            // cardDebtOutstanding
            // 
            cardDebtOutstanding.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            cardDebtOutstanding.BackColor = Color.White;
            cardDebtOutstanding.Controls.Add(lblDebtOutstandingTitle);
            cardDebtOutstanding.Controls.Add(lblTotalDebtOutstanding);
            cardDebtOutstanding.Location = new Point(12, 420);
            cardDebtOutstanding.Margin = new Padding(0);
            cardDebtOutstanding.Name = "cardDebtOutstanding";
            cardDebtOutstanding.Padding = new Padding(14);
            cardDebtOutstanding.Size = new Size(270, 70);
            cardDebtOutstanding.TabIndex = 2;
            // 
            // lblDebtOutstandingTitle
            // 
            lblDebtOutstandingTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblDebtOutstandingTitle.ForeColor = Color.FromArgb(96, 111, 127);
            lblDebtOutstandingTitle.Location = new Point(14, 8);
            lblDebtOutstandingTitle.Name = "lblDebtOutstandingTitle";
            lblDebtOutstandingTitle.Size = new Size(240, 20);
            lblDebtOutstandingTitle.TabIndex = 0;
            lblDebtOutstandingTitle.Text = "Total Debt Outstanding";
            // 
            // lblTotalDebtOutstanding
            // 
            lblTotalDebtOutstanding.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
            lblTotalDebtOutstanding.ForeColor = Color.FromArgb(31, 45, 61);
            lblTotalDebtOutstanding.Location = new Point(14, 30);
            lblTotalDebtOutstanding.Name = "lblTotalDebtOutstanding";
            lblTotalDebtOutstanding.Size = new Size(240, 32);
            lblTotalDebtOutstanding.TabIndex = 1;
            lblTotalDebtOutstanding.Text = "Tk 0.00";
            // 
            // cardOwedToMe
            // 
            cardOwedToMe.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            cardOwedToMe.BackColor = Color.White;
            cardOwedToMe.Controls.Add(lblOwedToMeTitle);
            cardOwedToMe.Controls.Add(lblTotalOwedToMe);
            cardOwedToMe.Location = new Point(294, 420);
            cardOwedToMe.Margin = new Padding(0);
            cardOwedToMe.Name = "cardOwedToMe";
            cardOwedToMe.Padding = new Padding(14);
            cardOwedToMe.Size = new Size(270, 70);
            cardOwedToMe.TabIndex = 3;
            // 
            // lblOwedToMeTitle
            // 
            lblOwedToMeTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblOwedToMeTitle.ForeColor = Color.FromArgb(96, 111, 127);
            lblOwedToMeTitle.Location = new Point(14, 8);
            lblOwedToMeTitle.Name = "lblOwedToMeTitle";
            lblOwedToMeTitle.Size = new Size(240, 20);
            lblOwedToMeTitle.TabIndex = 0;
            lblOwedToMeTitle.Text = "Total Owed to Me";
            // 
            // lblTotalOwedToMe
            // 
            lblTotalOwedToMe.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
            lblTotalOwedToMe.ForeColor = Color.FromArgb(31, 45, 61);
            lblTotalOwedToMe.Location = new Point(14, 30);
            lblTotalOwedToMe.Name = "lblTotalOwedToMe";
            lblTotalOwedToMe.Size = new Size(240, 32);
            lblTotalOwedToMe.TabIndex = 1;
            lblTotalOwedToMe.Text = "Tk 0.00";
            // 
            // cardNetDebt
            // 
            cardNetDebt.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            cardNetDebt.BackColor = Color.White;
            cardNetDebt.Controls.Add(lblNetDebtTitle);
            cardNetDebt.Controls.Add(lblNetDebtPosition);
            cardNetDebt.Location = new Point(576, 420);
            cardNetDebt.Margin = new Padding(0);
            cardNetDebt.Name = "cardNetDebt";
            cardNetDebt.Padding = new Padding(14);
            cardNetDebt.Size = new Size(270, 70);
            cardNetDebt.TabIndex = 4;
            // 
            // lblNetDebtTitle
            // 
            lblNetDebtTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblNetDebtTitle.ForeColor = Color.FromArgb(96, 111, 127);
            lblNetDebtTitle.Location = new Point(14, 8);
            lblNetDebtTitle.Name = "lblNetDebtTitle";
            lblNetDebtTitle.Size = new Size(240, 20);
            lblNetDebtTitle.TabIndex = 0;
            lblNetDebtTitle.Text = "Net Debt Position";
            // 
            // lblNetDebtPosition
            // 
            lblNetDebtPosition.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
            lblNetDebtPosition.ForeColor = Color.FromArgb(36, 121, 87);
            lblNetDebtPosition.Location = new Point(14, 30);
            lblNetDebtPosition.Name = "lblNetDebtPosition";
            lblNetDebtPosition.Size = new Size(240, 32);
            lblNetDebtPosition.TabIndex = 1;
            lblNetDebtPosition.Text = "Tk 0.00";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 247, 250);
            ClientSize = new Size(900, 620);
            Controls.Add(tabMain);
            Controls.Add(lblMainTitle);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Personal Finance Dashboard";
            tabMain.ResumeLayout(false);
            tabFinance.ResumeLayout(false);
            cardIncome.ResumeLayout(false);
            cardExpenses.ResumeLayout(false);
            cardNetBalance.ResumeLayout(false);
            addTransactionCard.ResumeLayout(false);
            addTransactionCard.PerformLayout();
            transactionsCard.ResumeLayout(false);
            ((ISupportInitialize)dgvTransactions).EndInit();
            tabDebtTracker.ResumeLayout(false);
            addDebtCard.ResumeLayout(false);
            addDebtCard.PerformLayout();
            debtsCard.ResumeLayout(false);
            ((ISupportInitialize)dgvDebts).EndInit();
            cardDebtOutstanding.ResumeLayout(false);
            cardOwedToMe.ResumeLayout(false);
            cardNetDebt.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
