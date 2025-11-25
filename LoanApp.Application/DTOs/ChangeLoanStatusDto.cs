using LoanApp.Domain.Enums;

namespace LoanApp.Application.DTOs
{
    public class ChangeLoanStatusDto
    {
        public LoanStatus Status { get; set; }
    }
}