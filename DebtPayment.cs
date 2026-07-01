using System;

namespace PersonalFinanceDashboard
{
    public class DebtPayment
    {
        public int PaymentId { get; set; }
        public int DebtId { get; set; }
        public int UserId { get; set; }
        public decimal PaymentAmount { get; set; }
        public DateTime PaymentDate { get; set; }
    }
}
