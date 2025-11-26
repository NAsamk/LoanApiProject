using LoanApp.Domain.Entities;
using System.Threading.Tasks;

namespace LoanApp.Application.Interfaces.Repositories
{
    public interface IUserRepository
    {
      
        Task<User?> GetByIdAsync(int id);
        Task<User?> GetByUsernameAsync(string username);

        Task<bool> ExistsAsync(string email, string username);
        Task AddAsync(User user);
        Task UpdateAsync(User user);
    }
}