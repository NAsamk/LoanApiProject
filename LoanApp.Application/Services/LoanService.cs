using LoanApp.Application.DTOs;
using LoanApp.Application.Interfaces.Repositories;
using LoanApp.Application.Interfaces.Services;
using LoanApp.Domain.Entities;
using LoanApp.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LoanApp.Application.Services
{
    public class LoanService : ILoanService
    {
        private readonly ILoanRepository _loanRepository;
        private readonly IUserRepository _userRepo; // <--- ეს ველი აუცილებელია!

        // კონსტრუქტორში შემოგვაქვს ორივე რეპოზიტორი
        public LoanService(ILoanRepository loanRepository, IUserRepository userRepo)
        {
            _loanRepository = loanRepository;
            _userRepo = userRepo; // <--- აქ ვანიჭებთ მნიშვნელობას
        }

        public async Task AddLoanAsync(int userId, LoanCreateDto dto)
        {
            // 1. ვამოწმებთ მომხმარებელს (ახლა _userRepo უკვე არსებობს)
            var user = await _userRepo.GetByIdAsync(userId);

            if (user == null)
                throw new Exception("მომხმარებელი არ მოიძებნა");

            if (user.IsBlocked)
                throw new Exception("მომხმარებელი დაბლოკილია და ვერ აიღებს სესხს");

            // Currency-ის დაპარსვა (String -> Enum)
            // თუ არასწორი ვალუტაა, TryParse დააბრუნებს false-ს
            if (!Enum.TryParse(dto.Currency, out Currency currencyEnum))
            {
                throw new Exception("არასწორი ვალუტა. დასაშვებია: GEL, USD, EUR");
            }

            // 2. ვქმნით სესხის ობიექტს
            var loan = new Loan
            {
                Amount = dto.Amount,
                PeriodMonths = dto.PeriodMonths, // DTO-ში PeriodMonths ქვია
                LoanType = dto.LoanType,         // DTO-ში LoanType ქვია
                Currency = currencyEnum,
                Status = LoanStatus.Processing,
                UserId = userId,
                CreatedAt = DateTime.UtcNow
            };

            // 3. ვინახავთ ბაზაში
            await _loanRepository.AddAsync(loan);
        }

        public async Task<List<Loan>> GetUserLoansAsync(int userId)
        {
            return await _loanRepository.GetLoansByUserIdAsync(userId);
        }
    }
}