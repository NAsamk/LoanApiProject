using LoanApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LoanApp.Infrastructure.Configurations
{
    public class LoanConfiguration : IEntityTypeConfiguration<Loan>
    {
        public void Configure(EntityTypeBuilder<Loan> builder)
        {
            builder.HasKey(x => x.Id);

            // აქაც ვუთითებთ decimal ტიპს
            builder.Property(x => x.Amount)
                   .HasColumnType("decimal(18,2)")
                   .IsRequired();

            builder.Property(x => x.PeriodMonths).IsRequired();
            builder.Property(x => x.LoanType).IsRequired();
            builder.Property(x => x.Currency).IsRequired();
            builder.Property(x => x.Status).IsRequired();

            builder.Property(x => x.CreatedAt)
                   .HasDefaultValueSql("GETUTCDATE()");

            // კავშირი უკვე გაწერილია User-ის მხრიდან, მაგრამ აქაც შეიძლება იყოს
            builder.HasOne(l => l.User)
                   .WithMany(u => u.Loans)
                   .HasForeignKey(l => l.UserId);
        }
    }
}