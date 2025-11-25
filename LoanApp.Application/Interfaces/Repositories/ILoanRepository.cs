using LoanApp.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LoanApp.Application.Interfaces.Repositories
{
    public interface ILoanRepository
    {
        Task AddAsync(Loan loan);
        Task<List<Loan>> GetLoansByUserIdAsync(int userId);
        Task<List<Loan>> GetAllAsync();
        // ახალი მეთოდები:
        Task<Loan?> GetByIdAsync(int id); // კონკრეტული სესხის პოვნა
        Task UpdateAsync(Loan loan);      // განახლება
        Task DeleteAsync(Loan loan);      // წაშლა
    }
}