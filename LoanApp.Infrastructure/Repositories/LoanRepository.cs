using LoanApp.Application.Interfaces.Repositories;
using LoanApp.Domain.Entities;
using LoanApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore; // აუცილებელია ToListAsync-ისთვის
using System.Collections.Generic; // აუცილებელია List-ისთვის
using System.Linq; // აუცილებელია Where-ისთვის
using System.Threading.Tasks;

namespace LoanApp.Infrastructure.Repositories
{
    public class LoanRepository : ILoanRepository
    {
        private readonly LoanDbContext _context;

        public LoanRepository(LoanDbContext context)
        {
            _context = context;
        }

        // მეთოდის იმპლემენტაცია (User-ის სესხების წამოღება)
        public async Task<List<Loan>> GetLoansByUserIdAsync(int userId)
        {
            return await _context.Loans
                                 .Where(x => x.UserId == userId)
                                 .ToListAsync();
        }

        // მეთოდის იმპლემენტაცია (სესხის დამატება)
        public async Task AddAsync(Loan loan)
        {
            await _context.Loans.AddAsync(loan);
            await _context.SaveChangesAsync();
        }
    }
}