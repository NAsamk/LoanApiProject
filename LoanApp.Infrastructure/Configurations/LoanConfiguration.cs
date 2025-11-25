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

            // --- აი, ეს ხაზი ასწორებს შენს შეცდომას ---
            builder.Property(x => x.Amount)
                   .HasColumnType("decimal(18,2)") // 18 ციფრი, 2 მძიმის შემდეგ
                   .IsRequired();
            // ------------------------------------------

            builder.Property(x => x.PeriodMonths).IsRequired();
            builder.Property(x => x.LoanType).IsRequired();

            // Currency-ს ვინახავთ როგორც string (nvarchar) ან int (თუ enum-ად გინდა)
            // ამ შემთხვევაში, რადგან კონვერტაციას ვაკეთებთ, იყოს string
            builder.Property(x => x.Currency)
                   .HasConversion<string>() // Enum-ს შეინახავს როგორც "GEL", "USD" ბაზაში
                   .IsRequired();

            builder.Property(x => x.Status).IsRequired();

            builder.Property(x => x.CreatedAt)
                   .HasDefaultValueSql("GETUTCDATE()");

            // კავშირი User-თან
            builder.HasOne(l => l.User)
                   .WithMany(u => u.Loans)
                   .HasForeignKey(l => l.UserId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}