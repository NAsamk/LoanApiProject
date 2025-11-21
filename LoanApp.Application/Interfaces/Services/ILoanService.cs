using LoanApp.Application.DTOs;
using LoanApp.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LoanApp.Application.Interfaces.Services
{
    public interface ILoanService
    {
        Task AddLoanAsync(int userId, LoanCreateDto dto);
        Task<List<Loan>> GetUserLoansAsync(int userId);

        // ახალი მეთოდები:
        Task UpdateLoanAsync(int userId, int loanId, LoanUpdateDto dto);
        Task DeleteLoanAsync(int userId, int loanId);
    }
}