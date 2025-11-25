using LoanApp.Application.DTOs;
using LoanApp.Application.Interfaces.Repositories;
using LoanApp.Application.Interfaces.Services;
using LoanApp.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using BCrypt.Net;
                                

namespace LoanApp.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepo;
        private readonly IConfiguration _configuration;

        public AuthService(IUserRepository userRepo, IConfiguration configuration)
        {
            _userRepo = userRepo;
            _configuration = configuration;
        }

        public async Task RegisterAsync(UserRegisterDto dto)
        {
            if (await _userRepo.ExistsAsync(dto.Email, dto.Username))
            {
                throw new Exception("მომხმარებელი ამ მეილით ან username-ით უკვე არსებობს.");
            }

            string passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            var user = new User
            {
                Firstname = dto.FirstName,
                Lastname = dto.LastName,
                Username = dto.Username,
                Email = dto.Email,
                Age = dto.Age,
                MonthlyIncome = dto.MonthlyIncome,
                Role = "User",
                PasswordHash = passwordHash,
                IsBlocked = false
            };

            await _userRepo.AddAsync(user);
        }

        public async Task<string> LoginAsync(UserLoginDto dto)
        {
            var user = await _userRepo.GetByUsernameAsync(dto.Username);
            if (user == null) throw new Exception("მომხმარებელი ან პაროლი არასწორია.");

            if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            {
                throw new Exception("მომხმარებელი ან პაროლი არასწორია.");
            }

            return GenerateToken(user);
        }

        private string GenerateToken(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role)
            };

            // Use the same long key from config or fallback
            var keyString = _configuration["JwtSettings:Key"] ?? "SuperSecretKeyForLoanAppThatIsLongEnoughForSHA512_AtLeast64CharactersLong_2024!";

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyString));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.Now.AddDays(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}