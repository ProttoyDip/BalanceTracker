using System;

namespace PersonalFinanceDashboard
{
    public class Transaction
    {
        public string Type { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public string Note { get; set; } = string.Empty;
    }
}
