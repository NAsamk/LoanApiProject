using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace LoanApp.Infrastructure.Data
{
    public class LoanDbContextFactory : IDesignTimeDbContextFactory<LoanDbContext>
    {
        public LoanDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<LoanDbContext>();

            // აქ ვუთითებთ კონექშენს პირდაპირ, რომ მიგრაციამ დაინახოს
            optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=LoanAppDb;Trusted_Connection=True;MultipleActiveResultSets=true");

            return new LoanDbContext(optionsBuilder.Options);
        }
    }
}