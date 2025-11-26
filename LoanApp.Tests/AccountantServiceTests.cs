using FluentAssertions;
using LoanApp.Application.DTOs;
using LoanApp.Application.Interfaces.Repositories;
using LoanApp.Application.Services;
using LoanApp.Domain.Entities;
using LoanApp.Domain.Enums;
using Moq;
using Xunit;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LoanApp.Tests
{
    public class AccountantServiceTests
    {
        private readonly Mock<ILoanRepository> _loanRepoMock;
        private readonly Mock<IUserRepository> _userRepoMock;
        private readonly AccountantService _service;

        public AccountantServiceTests()
        {
            _loanRepoMock = new Mock<ILoanRepository>();
            _userRepoMock = new Mock<IUserRepository>();
            _service = new AccountantService(_loanRepoMock.Object, _userRepoMock.Object);
        }

        [Fact]
        public async Task ChangeLoanStatus_ShouldUpdateStatus_WhenLoanExists()
        {
            int loanId = 1;
            var loan = new Loan
            {
                Id = loanId,
                Status = LoanStatus.Processing,
                Amount = 100,
                Currency = Currency.GEL, 
                PeriodMonths = 12,
                UserId = 1
            };

            _loanRepoMock.Setup(r => r.GetByIdAsync(loanId)).ReturnsAsync(loan);
            var dto = new ChangeLoanStatusDto { Status = LoanStatus.Approved };

            await _service.ChangeLoanStatusAsync(loanId, dto);

            loan.Status.Should().Be(LoanStatus.Approved);
            _loanRepoMock.Verify(r => r.UpdateAsync(loan), Times.Once);
        }

        [Fact]
        public async Task BlockUser_ShouldSetIsBlockedTrue_WhenUserExists()
        {
            int userId = 1;
            var user = new User
            {
                Id = userId,
                IsBlocked = false,
                Firstname = "Test",
                Lastname = "User",
                Username = "testuser",
                Email = "t@t.com",
                Age = 20,
                Role = UserRole.User
            };

            _userRepoMock.Setup(r => r.GetByIdAsync(userId)).ReturnsAsync(user);

            await _service.BlockUserAsync(userId);

            user.IsBlocked.Should().BeTrue();
            _userRepoMock.Verify(r => r.UpdateAsync(user), Times.Once);
        }

        [Fact]
        public async Task GetAllLoans_ShouldReturnListOfLoans()
        {
            var loans = new List<Loan>
            {
                new Loan { Id = 1, Amount = 100, Currency = Currency.GEL }, 
                new Loan { Id = 2, Amount = 200, Currency = Currency.USD }  
            };

            _loanRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(loans);

            var result = await _service.GetAllLoansAsync();

            result.Should().HaveCount(2);
        }
    }
}