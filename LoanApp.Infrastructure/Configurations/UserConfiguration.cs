using LoanApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LoanApp.Infrastructure.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Firstname).IsRequired().HasMaxLength(50);
            builder.Property(x => x.Lastname).IsRequired().HasMaxLength(50);
            builder.Property(x => x.Username).IsRequired().HasMaxLength(50);
            builder.HasIndex(x => x.Username).IsUnique();

            builder.Property(x => x.Email).IsRequired().HasMaxLength(100);

            // --- ესეც decimal-ია და გასწორება სჭირდება ---
            builder.Property(x => x.MonthlyIncome)
                   .HasColumnType("decimal(18,2)")
                   .IsRequired();
            // ---------------------------------------------

            builder.Property(x => x.PasswordHash).IsRequired();
            builder.Property(x => x.Role).IsRequired();
            builder.Property(x => x.IsBlocked).HasDefaultValue(false);
        }
    }
}