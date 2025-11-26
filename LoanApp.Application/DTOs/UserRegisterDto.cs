namespace LoanApp.Application.DTOs
{
    public class UserRegisterDto
    {
        public required string Username { get; set; }
        public required string Password { get; set; }
        public required string Email { get; set; }

        public required string Firstname { get; set; }
        public required string Lastname { get; set; }
        public int Age { get; set; }
        public decimal MonthlyIncome { get; set; }
    }
}