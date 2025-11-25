using LoanApp.Domain.Enums;

namespace LoanApp.Application.DTOs
{
    public class LoanUpdateDto
    {
        public decimal Amount { get; set; }
        public int PeriodMonths { get; set; }

        // ვანიჭებთ საწყის მნიშვნელობას, რათა თავიდან ავიცილოთ Warning
        public string Currency { get; set; } = string.Empty;

        public LoanType LoanType { get; set; }
    }
}


