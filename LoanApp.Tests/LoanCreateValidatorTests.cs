using FluentValidation.TestHelper;
using LoanApp.Application.DTOs;
using LoanApp.Application.Validators;
using LoanApp.Domain.Enums;
using Xunit;

namespace LoanApp.Tests
{
    public class LoanCreateValidatorTests
    {
        private readonly LoanCreateValidator _validator;

        public LoanCreateValidatorTests()
        {
            _validator = new LoanCreateValidator();
        }

        [Fact]
        public void Should_Have_Error_When_Amount_Is_Zero_Or_Negative()
        {
            
            var model = new LoanCreateDto { Amount = 0, Currency = "GEL", PeriodMonths = 12 };

            
            var result = _validator.TestValidate(model);
            result.ShouldHaveValidationErrorFor(x => x.Amount);
        }

        [Fact]
        public void Should_Not_Have_Error_When_Amount_Is_Positive()
        {
            
            var model = new LoanCreateDto { Amount = 100, Currency = "GEL", PeriodMonths = 12, LoanType = LoanType.FastLoan };

           
            var result = _validator.TestValidate(model);
            result.ShouldNotHaveValidationErrorFor(x => x.Amount);
        }
    }
}