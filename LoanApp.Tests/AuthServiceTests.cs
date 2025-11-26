using FluentAssertions;
using LoanApp.Application.DTOs;
using LoanApp.Application.Interfaces.Repositories;
using LoanApp.Application.Services;
using LoanApp.Domain.Entities;
using LoanApp.Domain.Enums;
using Microsoft.Extensions.Configuration;
using Moq;


namespace LoanApp.Tests
{
    public class AuthServiceTests
    {
        private readonly Mock<IUserRepository> _userRepoMock;
        private readonly Mock<IConfiguration> _configMock;
        private readonly AuthService _authService;

        public AuthServiceTests()
        {
            _userRepoMock = new Mock<IUserRepository>();
            _configMock = new Mock<IConfiguration>();
            _authService = new AuthService(_userRepoMock.Object, _configMock.Object);
        }

        [Fact]
        public async Task RegisterAsync_ShouldThrowException_WhenUserExists()
        {
            var dto = new UserRegisterDto
            {
                Email = "test@test.com",
                Username = "testuser",
                Password = "password",
                Firstname = "Nino",
                Lastname = "Samkanashvili",
                Age = 22,
                MonthlyIncome = 1500
            };

            _userRepoMock.Setup(x => x.ExistsAsync(dto.Email, dto.Username)).ReturnsAsync(true);

            Func<Task> act = async () => await _authService.RegisterAsync(dto);

            await act.Should().ThrowAsync<Exception>()
                     .WithMessage("*უკვე არსებობს*");
        }

        [Fact]
        public async Task RegisterAsync_ShouldCreateUser_WhenUserDoesNotExist()
        {
            var dto = new UserRegisterDto
            {
                Email = "new@test.com",
                Username = "newuser",
                Password = "password",
                Firstname = "Ana",
                Lastname = "Dolidze",
                Age = 25,
                MonthlyIncome = 2000
            };

            _userRepoMock.Setup(x => x.ExistsAsync(dto.Email, dto.Username)).ReturnsAsync(false);

            await _authService.RegisterAsync(dto);

            
            _userRepoMock.Verify(x => x.AddAsync(It.IsAny<User>()), Times.Once);
        }
    }
}