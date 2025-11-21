using System.Collections.Generic;

namespace LoanApp.Domain.Entities
{
    public class User
    {
        public int Id { get; set; }

        // საწყისი მნიშვნელობები (= string.Empty)
        public string Firstname { get; set; } = string.Empty;
        public string Lastname { get; set; } = string.Empty;

        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public int Age { get; set; }
        public decimal MonthlyIncome { get; set; }

        public bool IsBlocked { get; set; } = false;

        public string PasswordHash { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;

        // კოლექციის ინიციალიზაცია (= new List<Loan>())
        public ICollection<Loan> Loans { get; set; } = new List<Loan>();
    }
}