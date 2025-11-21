using LoanApp.Application.DTOs;
using System.Threading.Tasks;

namespace LoanApp.Application.Interfaces.Services
{
    public interface IAuthService
    {
        Task RegisterAsync(UserRegisterDto dto);
        Task<string> LoginAsync(UserLoginDto dto); // აბრუნებს ტოკენს (string)
    }
}