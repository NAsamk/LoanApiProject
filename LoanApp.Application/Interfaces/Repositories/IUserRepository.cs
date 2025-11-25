using LoanApp.Domain.Entities;
using System.Threading.Tasks;

namespace LoanApp.Application.Interfaces.Repositories
{
    public interface IUserRepository
    {
        Task<User> GetByIdAsync(int id);
        Task<User> GetByUsernameAsync(string username); // ეს დაემატა
        Task AddAsync(User user); // ეს დაემატა
        Task<bool> ExistsAsync(string email, string username); // დუბლიკატების შესამოწმებლად
        Task UpdateAsync(User user);
    }
}