using LoanApp.Domain.Enums;
using System.Collections.Generic;

namespace LoanApp.Domain.Entities
{
    public class User
    {
        public int Id { get; set; }

        public required string Firstname { get; set; } = string.Empty;
        public required string Lastname { get; set; } = string.Empty;
        public required string Username { get; set; } = string.Empty;
        public required string Email { get; set; } = string.Empty;
        public int Age { get; set; }
        public decimal MonthlyIncome { get; set; }
        public bool IsBlocked { get; set; } = false;
        public string PasswordHash { get; set; } = string.Empty;
        public UserRole Role { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Loan> Loans { get; set; } = new List<Loan>();
    }
}


      

      
      
   