using FluentValidation;
using LoanApp.Application.DTOs;

namespace LoanApp.Application.Validators
{
    public class UserRegisterValidator : AbstractValidator<UserRegisterDto>
    {
        public UserRegisterValidator()
        {
            RuleFor(x => x.Username)
                .NotEmpty().WithMessage("სახელი აუცილებელია")
                .Length(3, 20).WithMessage("სახელი უნდა იყოს 3-დან 20 სიმბოლომდე");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("ელ. ფოსტა აუცილებელია")
                .EmailAddress().WithMessage("არასწორი მეილის ფორმატი");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("პაროლი აუცილებელია")
                .MinimumLength(6).WithMessage("პაროლი უნდა იყოს მინიმუმ 6 სიმბოლო");

            RuleFor(x => x.Age)
                .GreaterThan(18).WithMessage("ასაკი უნდა იყოს 18-ზე მეტი");

            RuleFor(x => x.MonthlyIncome)
                .GreaterThan(0).WithMessage("შემოსავალი უნდა იყოს დადებითი");
        }
    }
}