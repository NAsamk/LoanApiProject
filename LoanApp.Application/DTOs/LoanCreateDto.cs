using LoanApp.Domain.Enums;

namespace LoanApp.Application.DTOs
{
    public class LoanCreateDto
    {
        public required decimal Amount { get; set; }
        public required int PeriodMonths { get; set; }     
        public required string Currency { get; set; }
        public LoanType LoanType { get; set; }
    } 
}