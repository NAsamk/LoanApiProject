using FluentAssertions;
using LoanApp.Application.DTOs;
using LoanApp.Application.Interfaces.Repositories;
using LoanApp.Application.Services;
using LoanApp.Domain.Entities;
using LoanApp.Domain.Enums;
using Moq;
using Xunit;
using System;
using System.Threading.Tasks;

namespace LoanApp.Tests
{
    public class LoanServiceTests
    {
        private readonly Mock<ILoanRepository> _loanRepoMock;
        private readonly Mock<IUserRepository> _userRepoMock;
        private readonly LoanService _loanService;

        public LoanServiceTests()
        {
            _loanRepoMock = new Mock<ILoanRepository>();
            _userRepoMock = new Mock<IUserRepository>();
            _loanService = new LoanService(_loanRepoMock.Object, _userRepoMock.Object);
        }

        [Fact]
        public async Task AddLoanAsync_ShouldThrowException_WhenUserIsBlocked()
        {
           
            int userId = 1;

           
            var blockedUser = new User
            {
                Id = userId,
                IsBlocked = true,
                Firstname = "Bad",
                Lastname = "User",
                Username = "baduser",
                Email = "bad@test.com",
                Age = 40,
                Role = UserRole.User
            };

            _userRepoMock.Setup(repo => repo.GetByIdAsync(userId))
                         .ReturnsAsync(blockedUser);

            var dto = new LoanCreateDto
            {
                Amount = 100,
                Currency = "GEL",
                PeriodMonths = 12,
                LoanType = LoanType.FastLoan
            };

            
            Func<Task> act = async () => await _loanService.AddLoanAsync(userId, dto);

           
            await act.Should().ThrowAsync<Exception>()
                     .WithMessage("*დაბლოკილი*");
        }

        [Fact]
        public async Task AddLoanAsync_ShouldAddLoan_WhenUserIsActive()
        {
            
            int userId = 1;

            
            var activeUser = new User
            {
                Id = userId,
                IsBlocked = false,
                Firstname = "Good",
                Lastname = "User",
                Username = "gooduser",
                Email = "good@test.com",
                Age = 22,
                Role = UserRole.User
            };

            _userRepoMock.Setup(repo => repo.GetByIdAsync(userId))
                         .ReturnsAsync(activeUser);

            var dto = new LoanCreateDto
            {
                Amount = 500,
                Currency = "GEL",
                PeriodMonths = 6,
                LoanType = LoanType.AutoLoan
            };

           
            await _loanService.AddLoanAsync(userId, dto);

            
            _loanRepoMock.Verify(repo => repo.AddAsync(It.IsAny<Loan>()), Times.Once);
        }

        [Fact]
        public async Task AddLoanAsync_ShouldThrowException_WhenCurrencyIsInvalid()
        {
           
            int userId = 1;

           
            var activeUser = new User { Id = userId, IsBlocked = false, Firstname = "Test", Lastname = "Currency", Username = "curruser", Email = "curr@test.com", Age = 35, Role = UserRole.User };

            _userRepoMock.Setup(repo => repo.GetByIdAsync(userId))
                         .ReturnsAsync(activeUser);

            var dto = new LoanCreateDto
            {
                Amount = 100,
                Currency = "INVALID",
                PeriodMonths = 12,
                LoanType = LoanType.FastLoan
            };

            
            Func<Task> act = async () => await _loanService.AddLoanAsync(userId, dto);

            
            await act.Should().ThrowAsync<Exception>()
                     .WithMessage("*არასწორი ვალუტა*");
        }
    }
}