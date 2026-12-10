using SalesManager.Util;

namespace SalesManager.UI
{
    public partial class SalesPaymentForm : Form
    {
        private readonly decimal _amountDue;

        public decimal PaymentAmount { get; private set; }
        public string PaymentMethod { get; private set; } = PaymentMethods.Cash;

        public SalesPaymentForm(decimal amountDue, string title)
        {
            InitializeComponent();

            _amountDue = amountDue;
            Text = title;
            lblTitle.Text = title;
            lblAmountDue.Text = amountDue.ToString("C2");
            numPaymentAmount.Value = Math.Min(numPaymentAmount.Maximum, Math.Max(numPaymentAmount.Minimum, amountDue));
            UpdateChange();
        }

        private void UpdateChange()
        {
            decimal change = Math.Max(0m, numPaymentAmount.Value - _amountDue);
            lblChange.Text = change.ToString("C2");
            btnPay.Enabled = numPaymentAmount.Value >= _amountDue;
        }

        private void numPaymentAmount_ValueChanged(object sender, EventArgs e)
        {
            UpdateChange();
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            if (numPaymentAmount.Value < _amountDue)
            {
                MessageBox.Show("Payment must cover the amount due.", "Payment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PaymentAmount = numPaymentAmount.Value;
            PaymentMethod = cmbPaymentMethod.Text;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
