using LoanApp.Domain.Enums;
using System;

namespace LoanApp.Domain.Entities
{
    public class Loan
    {
        public int Id { get; set; }

        public LoanType LoanType { get; set; }
        public decimal Amount { get; set; }
        public Currency Currency { get; set; }
        public int PeriodMonths { get; set; }

        public LoanStatus Status { get; set; } = LoanStatus.Processing;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Foreign Key
        public int UserId { get; set; }

        // Fix: null! ეუბნება კომპილატორს, რომ ეს ველი შეივსება მოგვიანებით (EF-ის მიერ)
        public User User { get; set; } = null!;
    }
}