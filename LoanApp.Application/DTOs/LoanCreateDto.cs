using LoanApp.Domain.Enums;

namespace LoanApp.Application.DTOs
{
    public class LoanCreateDto
    {
        public decimal Amount { get; set; }
        public int PeriodMonths { get; set; }     
        public string Currency { get; set; }
        public LoanType LoanType { get; set; }
    }
}