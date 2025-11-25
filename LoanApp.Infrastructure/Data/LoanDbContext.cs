using LoanApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LoanApp.Infrastructure.Data
{
    public class LoanDbContext : DbContext
    {
        public LoanDbContext(DbContextOptions<LoanDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Loan> Loans { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ეს ხაზი ეძებს ყველა Configuration ფაილს და ააქტიურებს მათ
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(LoanDbContext).Assembly);

            base.OnModelCreating(modelBuilder);
        }
    }
}