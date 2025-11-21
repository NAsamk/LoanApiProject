using FluentValidation;
using LoanApp.Application.DTOs;

namespace LoanApp.Application.Validators
{
    public class LoanCreateValidator : AbstractValidator<LoanCreateDto>
    {
        public LoanCreateValidator()
        {
            RuleFor(x => x.Amount)
                .GreaterThan(0).WithMessage("თანხა უნდა იყოს დადებითი");

            // PeriodMonths - სწორი სახელი
            RuleFor(x => x.PeriodMonths)
                .GreaterThan(0).WithMessage("პერიოდი უნდა იყოს მინიმუმ 1 თვე");

            RuleFor(x => x.Currency)
                .NotEmpty().WithMessage("ვალუტა აუცილებელია")
                .Must(c => c == "GEL" || c == "USD" || c == "EUR")
                .WithMessage("ვალუტა უნდა იყოს GEL, USD ან EUR");

            // LoanType - სწორი სახელი
            RuleFor(x => x.LoanType)
                .IsInEnum().WithMessage("სესხის ტიპი არასწორია");
        }
    }
}