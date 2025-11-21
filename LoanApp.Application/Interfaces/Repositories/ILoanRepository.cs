using LoanApp.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LoanApp.Application.Interfaces.Repositories
{
    public interface ILoanRepository
    {
        // სესხის დამატება
        Task AddAsync(Loan loan);

        // მომხმარებლის სესხების წამოღება (ეს აკლდა)
        Task<List<Loan>> GetLoansByUserIdAsync(int userId);
    }
}