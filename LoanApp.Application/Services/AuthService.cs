using BCrypt.Net;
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
using LoanApp.Domain.Enums;

using System.Threading.Tasks;
                                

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
                Firstname = dto.Firstname,
                Lastname = dto.Lastname,
                Username = dto.Username,
                Email = dto.Email,
                Age = dto.Age,
                MonthlyIncome = dto.MonthlyIncome,
                Role = UserRole.User,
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
            var jwtSection = _configuration.GetSection("JwtSettings");
            var keyString = jwtSection["Key"];
            var issuer = jwtSection["Issuer"];
            var audience = jwtSection["Audience"];
            var expiresMinutes = int.TryParse(jwtSection["ExpiresMinutes"], out var m) ? m : 60;

            if (string.IsNullOrWhiteSpace(keyString))
                throw new InvalidOperationException("JWT key is not configured.");

            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Name, user.Username),
        new Claim(ClaimTypes.Role, user.Role.ToString())
    };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyString));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expiresMinutes),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

    }
}