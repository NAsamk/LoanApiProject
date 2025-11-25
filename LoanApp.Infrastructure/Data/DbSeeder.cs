using LoanApp.Domain.Entities;
using BCrypt.Net;
using System.Linq;

namespace LoanApp.Infrastructure.Data
{
    public static class DbSeeder
    {
        public static void Seed(LoanDbContext context)
        {
            // ვამოწმებთ, არსებობს თუ არა ბაზაში თუნდაც ერთი ბუღალტერი
            if (!context.Users.Any(u => u.Role == "Accountant"))
            {
                // თუ არ არსებობს, ვქმნით ახალს
                var adminUser = new User
                {
                    Firstname = "Admin",
                    Lastname = "System",
                    Username = "admin",
                    Email = "admin@loanapp.com",
                    Age = 30,
                    MonthlyIncome = 5000,
                    Role = "Accountant", // როლი: ბუღალტერი
                    IsBlocked = false,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!") // პაროლი: Admin123!
                };

                context.Users.Add(adminUser);
                context.SaveChanges();
            }
        }
    }
}