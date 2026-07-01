using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace PersonalFinanceDashboard
{
    public partial class DebtPaymentForm : Form
    {
        private readonly DebtRepository repository;
        private readonly List<Debt> payableDebts;

        public DebtPaymentForm(List<Debt> debts, DebtRepository repository)
        {
            this.repository = repository;
            payableDebts = debts.Where(debt => debt.Outstanding > 0).ToList();

            InitializeComponent();
            LoadDebtOptions();
            UpdateBalanceLabels();
        }

        private void LoadDebtOptions()
        {
            cmbDebtSelection.Items.Clear();

            foreach (Debt debt in payableDebts)
            {
                cmbDebtSelection.Items.Add(new DebtSelectionItem(debt));
            }

            if (cmbDebtSelection.Items.Count > 0)
            {
                cmbDebtSelection.SelectedIndex = 0;
            }
        }

        private void cmbDebtSelection_SelectedIndexChanged(object? sender, EventArgs e)
        {
            UpdateBalanceLabels();
        }

        private void txtPaymentAmount_TextChanged(object? sender, EventArgs e)
        {
            UpdateBalanceLabels();
        }

        private void btnConfirmPayment_Click(object? sender, EventArgs e)
        {
            Debt? selectedDebt = GetSelectedDebt();
            if (selectedDebt == null)
            {
                MessageBox.Show("Please select a debt.", "Invalid Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TryReadPositiveDecimal(txtPaymentAmount.Text, out decimal paymentAmount))
            {
                MessageBox.Show("Payment amount must be positive.", "Invalid Payment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPaymentAmount.Focus();
                return;
            }

            if (paymentAmount > selectedDebt.Outstanding)
            {
                MessageBox.Show("Payment amount cannot exceed the selected debt's outstanding balance.", "Invalid Payment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPaymentAmount.Focus();
                return;
            }

            DebtPayment payment = new DebtPayment
            {
                DebtId = selectedDebt.DebtId,
                PaymentAmount = paymentAmount,
                PaymentDate = dtpPaymentDate.Value.Date
            };

            try
            {
                repository.AddPayment(payment);
                repository.UpdateDebtAmountPaid(selectedDebt.DebtId, paymentAmount);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save payment.\n\n" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateBalanceLabels()
        {
            Debt? selectedDebt = GetSelectedDebt();
            decimal currentOutstanding = selectedDebt?.Outstanding ?? 0;
            decimal afterPaymentOutstanding = currentOutstanding;

            if (TryReadPositiveDecimal(txtPaymentAmount.Text, out decimal paymentAmount))
            {
                afterPaymentOutstanding = currentOutstanding - paymentAmount;
                if (afterPaymentOutstanding < 0)
                {
                    afterPaymentOutstanding = 0;
                }
            }

            lblCurrentOutstanding.Text = "Current Outstanding: " + FormatCurrency(currentOutstanding);
            lblAfterPaymentOutstanding.Text = "After Payment: " + FormatCurrency(afterPaymentOutstanding);
        }

        private Debt? GetSelectedDebt()
        {
            if (cmbDebtSelection.SelectedItem is DebtSelectionItem selectedItem)
            {
                return selectedItem.Debt;
            }

            return null;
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

        private class DebtSelectionItem
        {
            public DebtSelectionItem(Debt debt)
            {
                Debt = debt;
            }

            public Debt Debt { get; }

            public override string ToString()
            {
                return Debt.Name + " - " + Debt.Type + " - " + FormatCurrency(Debt.Outstanding);
            }
        }
    }
}
