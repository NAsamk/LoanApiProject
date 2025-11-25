using LoanApp.Application.Interfaces.Repositories;
using LoanApp.Domain.Entities;
using LoanApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace LoanApp.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly LoanDbContext _context;

        public UserRepository(LoanDbContext context)
        {
            _context = context;
        }

        // მომხმარებლის მოძებნა ID-ით
        public async Task<User> GetByIdAsync(int id)
        {
            return await _context.Users.FindAsync(id);
        }


        // მომხმარებლის მოძებნა Username-ით (ლოგინისთვის)
        public async Task<User> GetByUsernameAsync(string username)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
        }

        // ახალი მომხმარებლის დამატება (რეგისტრაციისთვის)
        public async Task AddAsync(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
        }

        // შემოწმება: არსებობს თუ არა მომხმარებელი ამ მეილით ან username-ით (ვალიდაციისთვის)
        public async Task<bool> ExistsAsync(string email, string username)
        {
            return await _context.Users.AnyAsync(u => u.Email == email || u.Username == username);
        }

        public async Task UpdateAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }

    }
}