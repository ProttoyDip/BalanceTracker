#nullable enable

using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace PersonalFinanceDashboard
{
    partial class DebtPaymentForm
    {
        private IContainer? components = null;

        private ModernCardPanel card = null!;
        private Label lblTitle = null!;
        private Label lblSelectDebt = null!;
        private ComboBox cmbDebtSelection = null!;
        private Label lblPaymentAmount = null!;
        private TextBox txtPaymentAmount = null!;
        private Label lblPaymentDate = null!;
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
            this.components = new Container();

            this.card = new ModernCardPanel();
            this.lblTitle = new Label();
            this.lblSelectDebt = new Label();
            this.cmbDebtSelection = new ComboBox();
            this.lblPaymentAmount = new Label();
            this.txtPaymentAmount = new TextBox();
            this.lblPaymentDate = new Label();
            this.dtpPaymentDate = new DateTimePicker();
            this.lblCurrentOutstanding = new Label();
            this.lblAfterPaymentOutstanding = new Label();
            this.btnConfirmPayment = new Button();
            this.btnCancel = new Button();

            this.card.SuspendLayout();
            this.SuspendLayout();

            // ===================== card =====================
            this.card.Location = new Point(16, 16);
            this.card.Size = new Size(428, 348);
            this.card.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.card.Controls.Add(this.lblTitle);
            this.card.Controls.Add(this.lblSelectDebt);
            this.card.Controls.Add(this.cmbDebtSelection);
            this.card.Controls.Add(this.lblPaymentAmount);
            this.card.Controls.Add(this.txtPaymentAmount);
            this.card.Controls.Add(this.lblPaymentDate);
            this.card.Controls.Add(this.dtpPaymentDate);
            this.card.Controls.Add(this.lblCurrentOutstanding);
            this.card.Controls.Add(this.lblAfterPaymentOutstanding);
            this.card.Controls.Add(this.btnConfirmPayment);
            this.card.Controls.Add(this.btnCancel);

            this.lblTitle.Location = new Point(14, 12);
            this.lblTitle.Size = new Size(340, 30);
            this.lblTitle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            this.lblTitle.ForeColor = Color.FromArgb(31, 45, 61);
            this.lblTitle.Text = "Record Debt Payment";

            this.lblSelectDebt.Location = new Point(14, 54);
            this.lblSelectDebt.Size = new Size(340, 18);
            this.lblSelectDebt.ForeColor = Color.FromArgb(78, 92, 108);
            this.lblSelectDebt.Text = "Select Debt";

            this.cmbDebtSelection.Location = new Point(14, 74);
            this.cmbDebtSelection.Size = new Size(340, 26);
            this.cmbDebtSelection.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbDebtSelection.SelectedIndexChanged += new System.EventHandler(this.cmbDebtSelection_SelectedIndexChanged);

            this.lblPaymentAmount.Location = new Point(14, 112);
            this.lblPaymentAmount.Size = new Size(340, 18);
            this.lblPaymentAmount.ForeColor = Color.FromArgb(78, 92, 108);
            this.lblPaymentAmount.Text = "Payment Amount";

            this.txtPaymentAmount.Location = new Point(14, 132);
            this.txtPaymentAmount.Size = new Size(340, 26);
            this.txtPaymentAmount.BorderStyle = BorderStyle.FixedSingle;
            this.txtPaymentAmount.TextChanged += new System.EventHandler(this.txtPaymentAmount_TextChanged);

            this.lblPaymentDate.Location = new Point(14, 170);
            this.lblPaymentDate.Size = new Size(340, 18);
            this.lblPaymentDate.ForeColor = Color.FromArgb(78, 92, 108);
            this.lblPaymentDate.Text = "Payment Date";

            this.dtpPaymentDate.Location = new Point(14, 190);
            this.dtpPaymentDate.Size = new Size(340, 26);
            this.dtpPaymentDate.Format = DateTimePickerFormat.Short;

            this.lblCurrentOutstanding.Location = new Point(14, 228);
            this.lblCurrentOutstanding.Size = new Size(340, 22);
            this.lblCurrentOutstanding.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            this.lblCurrentOutstanding.ForeColor = Color.FromArgb(31, 45, 61);
            this.lblCurrentOutstanding.Text = "Current Outstanding: Tk 0.00";

            this.lblAfterPaymentOutstanding.Location = new Point(14, 254);
            this.lblAfterPaymentOutstanding.Size = new Size(340, 22);
            this.lblAfterPaymentOutstanding.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            this.lblAfterPaymentOutstanding.ForeColor = Color.FromArgb(31, 45, 61);
            this.lblAfterPaymentOutstanding.Text = "After Payment: Tk 0.00";

            this.btnConfirmPayment.Location = new Point(14, 296);
            this.btnConfirmPayment.Size = new Size(166, 38);
            this.btnConfirmPayment.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.btnConfirmPayment.BackColor = Color.FromArgb(36, 121, 87);
            this.btnConfirmPayment.FlatStyle = FlatStyle.Flat;
            this.btnConfirmPayment.FlatAppearance.BorderSize = 0;
            this.btnConfirmPayment.ForeColor = Color.White;
            this.btnConfirmPayment.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            this.btnConfirmPayment.Cursor = Cursors.Hand;
            this.btnConfirmPayment.Text = "Confirm Payment";
            this.btnConfirmPayment.UseVisualStyleBackColor = false;
            this.btnConfirmPayment.Click += new System.EventHandler(this.btnConfirmPayment_Click);

            this.btnCancel.Location = new Point(188, 296);
            this.btnCancel.Size = new Size(166, 38);
            this.btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.btnCancel.BackColor = Color.FromArgb(96, 111, 127);
            this.btnCancel.FlatStyle = FlatStyle.Flat;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.ForeColor = Color.White;
            this.btnCancel.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            this.btnCancel.Cursor = Cursors.Hand;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.DialogResult = DialogResult.Cancel;
            this.btnCancel.UseVisualStyleBackColor = false;

            // ===================== DebtPaymentForm =====================
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(244, 247, 250);
            this.ClientSize = new Size(460, 380);
            this.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "DebtPaymentForm";
            this.Padding = new Padding(16);
            this.ShowInTaskbar = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Make Payment";
            this.Controls.Add(this.card);

            this.AcceptButton = this.btnConfirmPayment;
            this.CancelButton = this.btnCancel;

            this.card.ResumeLayout(false);
            this.card.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
