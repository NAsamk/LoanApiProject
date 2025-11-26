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
       
        Task<Loan?> GetByIdAsync(int id); 
        Task UpdateAsync(Loan loan);      
        Task DeleteAsync(Loan loan);      
    }
}