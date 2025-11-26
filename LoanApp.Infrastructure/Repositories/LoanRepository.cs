using LoanApp.Application.Interfaces.Repositories;
using LoanApp.Domain.Entities;
using LoanApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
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

        public async Task AddAsync(Loan loan)
        {
            await _context.Loans.AddAsync(loan);
            await _context.SaveChangesAsync();
        }

    
        public async Task<List<Loan>> GetAllAsync()
        {
            return await _context.Loans
                                 .Include(l => l.User)
                                 .ToListAsync();
        }

        public async Task<Loan?> GetByIdAsync(int id)
        {
            return await _context.Loans
                                 .Include(l => l.User)
                                 .FirstOrDefaultAsync(l => l.Id == id);
        }

       
        public async Task<List<Loan>> GetLoansByUserIdAsync(int userId)
        {
            return await _context.Loans
                                 .Where(l => l.UserId == userId)
                                 .ToListAsync();
        }

        public async Task UpdateAsync(Loan loan)
        {
            var existing = await _context.Loans.FindAsync(loan.Id);
            if (existing != null)
            {
                _context.Entry(existing).CurrentValues.SetValues(loan);
                await _context.SaveChangesAsync();
            }
        }

        
        public async Task DeleteAsync(Loan loan)
        {
            _context.Loans.Remove(loan);
            await _context.SaveChangesAsync();
        }
    }
}