using LoanApp.Application.DTOs;
using LoanApp.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LoanApp.Application.Interfaces.Services
{
    public interface ILoanService
    {
        // 1. სესხის დამატება
        Task AddLoanAsync(int userId, LoanCreateDto dto);

        // 2. მომხმარებლის სესხების წამოღება
        Task<List<Loan>> GetUserLoansAsync(int userId);
    }
}