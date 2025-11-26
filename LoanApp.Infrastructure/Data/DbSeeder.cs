using BCrypt.Net;
using LoanApp.Domain.Entities;
using LoanApp.Domain.Enums;
using System.Data;
using System.Linq;

namespace LoanApp.Infrastructure.Data
{
    public static class DbSeeder
    {
        public static void Seed(LoanDbContext context)
        {
           
            if (!context.Users.Any(u => u.Username == "admin"))
            {
                var adminUser = new User
                {
                    Firstname = "Admin",
                    Lastname = "System",
                    Username = "admin",
                    Email = "admin@loanapp.com",
                    Age = 30,
                    MonthlyIncome = 5000m,
                    Role = UserRole.Accountant,
                    IsBlocked = false,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!", workFactor: 12)
                };

                context.Users.Add(adminUser);
                context.SaveChanges();
            }
        }
    }
}
