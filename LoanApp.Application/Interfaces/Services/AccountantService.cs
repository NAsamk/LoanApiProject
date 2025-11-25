using LoanApp.Application.DTOs;
using LoanApp.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LoanApp.Application.Interfaces.Services
{
    public interface IAccountantService
    {
        Task<List<Loan>> GetAllLoansAsync();
        Task ChangeLoanStatusAsync(int loanId, ChangeLoanStatusDto dto);
        Task BlockUserAsync(int userId);
        Task UnblockUserAsync(int userId);
        Task DeleteLoanAsync(int loanId);
    }
}