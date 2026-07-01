using System;

namespace PersonalFinanceDashboard
{
    public class Debt
    {
        public int DebtId { get; set; }
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public decimal OriginalAmount { get; set; }
        public decimal InterestRate { get; set; }
        public decimal AmountPaid { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime CreatedAt { get; set; }

        public decimal Outstanding
        {
            get
            {
                decimal outstanding = OriginalAmount - AmountPaid;
                return outstanding < 0 ? 0 : outstanding;
            }
        }

        public string Status
        {
            get
            {
                if (Outstanding == 0)
                {
                    return "Paid";
                }

                if (DueDate.Date < DateTime.Today && Outstanding > 0)
                {
                    return "Overdue";
                }

                return "Pending";
            }
        }
    }
}
