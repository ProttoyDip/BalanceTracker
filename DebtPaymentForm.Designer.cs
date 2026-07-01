#nullable enable

using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace PersonalFinanceDashboard
{
    partial class DebtPaymentForm
    {
        private IContainer? components = null;

        private ComboBox cmbDebtSelection = null!;
        private TextBox txtPaymentAmount = null!;
        private DateTimePicker dtpPaymentDate = null!;
        private Label lblCurrentOutstanding = null!;
        private Label lblAfterPaymentOutstanding = null!;
        private Button btnConfirmPayment = null!;
        private Button btnCancel = null!;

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
            ClientSize = new Size(460, 380);
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "DebtPaymentForm";
            Padding = new Padding(16);
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Make Payment";

            ModernCardPanel card = new ModernCardPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(18)
            };

            TableLayoutPanel layout = new TableLayoutPanel
            {
                ColumnCount = 1,
                Dock = DockStyle.Fill,
                RowCount = 11
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));

            Label title = new Label
            {
                AutoSize = false,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point),
                ForeColor = Color.FromArgb(31, 45, 61),
                Text = "Record Debt Payment",
                TextAlign = ContentAlignment.MiddleLeft
            };

            cmbDebtSelection = new ComboBox
            {
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point),
                Margin = new Padding(0, 2, 0, 7)
            };
            cmbDebtSelection.SelectedIndexChanged += cmbDebtSelection_SelectedIndexChanged;

            txtPaymentAmount = new TextBox
            {
                BorderStyle = BorderStyle.FixedSingle,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point),
                Margin = new Padding(0, 2, 0, 7)
            };
            txtPaymentAmount.TextChanged += txtPaymentAmount_TextChanged;

            dtpPaymentDate = new DateTimePicker
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point),
                Format = DateTimePickerFormat.Short,
                Margin = new Padding(0, 2, 0, 7)
            };

            lblCurrentOutstanding = CreateBalanceLabel();
            lblAfterPaymentOutstanding = CreateBalanceLabel();

            TableLayoutPanel buttonLayout = new TableLayoutPanel
            {
                ColumnCount = 2,
                Dock = DockStyle.Fill,
                RowCount = 1
            };
            buttonLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            buttonLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

            btnConfirmPayment = CreateDialogButton("Confirm Payment", Color.FromArgb(36, 121, 87));
            btnConfirmPayment.Click += btnConfirmPayment_Click;
            btnCancel = CreateDialogButton("Cancel", Color.FromArgb(96, 111, 127));
            btnCancel.DialogResult = DialogResult.Cancel;

            buttonLayout.Controls.Add(btnConfirmPayment, 0, 0);
            buttonLayout.Controls.Add(btnCancel, 1, 0);

            layout.Controls.Add(title, 0, 0);
            layout.Controls.Add(CreateFieldLabel("Select Debt"), 0, 1);
            layout.Controls.Add(cmbDebtSelection, 0, 2);
            layout.Controls.Add(CreateFieldLabel("Payment Amount"), 0, 3);
            layout.Controls.Add(txtPaymentAmount, 0, 4);
            layout.Controls.Add(CreateFieldLabel("Payment Date"), 0, 5);
            layout.Controls.Add(dtpPaymentDate, 0, 6);
            layout.Controls.Add(lblCurrentOutstanding, 0, 7);
            layout.Controls.Add(lblAfterPaymentOutstanding, 0, 8);
            layout.Controls.Add(buttonLayout, 0, 10);

            card.Controls.Add(layout);
            Controls.Add(card);

            AcceptButton = btnConfirmPayment;
            CancelButton = btnCancel;

            ResumeLayout(false);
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

        private static Label CreateBalanceLabel()
        {
            return new Label
            {
                AutoSize = false,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point),
                ForeColor = Color.FromArgb(31, 45, 61),
                TextAlign = ContentAlignment.MiddleLeft
            };
        }

        private static Button CreateDialogButton(string text, Color backColor)
        {
            Button button = new Button
            {
                BackColor = backColor,
                Cursor = Cursors.Hand,
                Dock = DockStyle.Fill,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point),
                ForeColor = Color.White,
                Margin = new Padding(0, 4, 8, 0),
                Text = text,
                UseVisualStyleBackColor = false
            };

            button.FlatAppearance.BorderSize = 0;
            return button;
        }
    }
}
