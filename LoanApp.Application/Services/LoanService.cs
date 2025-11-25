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
        private readonly IUserRepository _userRepo; // ეს გვჭირდება ვალიდაციისთვის

        public LoanService(ILoanRepository loanRepository, IUserRepository userRepo)
        {
            _loanRepository = loanRepository;
            _userRepo = userRepo;
        }

        public async Task AddLoanAsync(int userId, LoanCreateDto dto)
        {
            // 1. ვამოწმებთ მომხმარებელს (არსებობს? დაბლოკილია?)
            var user = await _userRepo.GetByIdAsync(userId);

            if (user == null) throw new Exception("მომხმარებელი არ მოიძებნა");
            if (user.IsBlocked) throw new Exception("თქვენ დაბლოკილი ხართ და ვერ აიღებთ სესხს");

            // 2. ვალუტის გადაყვანა (Parsing)
            if (!Enum.TryParse(dto.Currency, out Currency currencyEnum))
            {
                throw new Exception("არასწორი ვალუტა. დასაშვებია: GEL, USD, EUR");
            }

            // 3. სესხის შექმნა
            var loan = new Loan
            {
                Amount = dto.Amount,
                PeriodMonths = dto.PeriodMonths,
                LoanType = dto.LoanType,
                Currency = currencyEnum,
                Status = LoanStatus.Processing, // დეფოლტად Processing
                UserId = userId,
                CreatedAt = DateTime.UtcNow
            };

            await _loanRepository.AddAsync(loan);
        }

        public async Task<List<Loan>> GetUserLoansAsync(int userId)
        {
            return await _loanRepository.GetLoansByUserIdAsync(userId);
        }

        // --- ეს მეთოდები აუცილებელია ინტერფეისის (ILoanService) დასაკმაყოფილებლად ---

        public async Task UpdateLoanAsync(int userId, int loanId, LoanUpdateDto dto)
        {
            var loan = await _loanRepository.GetByIdAsync(loanId);

            if (loan == null) throw new Exception("სესხი არ მოიძებნა");
            if (loan.UserId != userId) throw new Exception("უფლება არ გაქვთ!");
            if (loan.Status != LoanStatus.Processing) throw new Exception("დამუშავებული სესხის რედაქტირება აკრძალულია");

            if (!Enum.TryParse(dto.Currency, out Currency currencyEnum))
                throw new Exception("არასწორი ვალუტა");

            loan.Amount = dto.Amount;
            loan.PeriodMonths = dto.PeriodMonths;
            loan.Currency = currencyEnum;
            loan.LoanType = dto.LoanType;

            await _loanRepository.UpdateAsync(loan);
        }

        public async Task DeleteLoanAsync(int userId, int loanId)
        {
            var loan = await _loanRepository.GetByIdAsync(loanId);

            if (loan == null) throw new Exception("სესხი არ მოიძებნა");
            if (loan.UserId != userId) throw new Exception("უფლება არ გაქვთ!");
            if (loan.Status != LoanStatus.Processing) throw new Exception("დამუშავებული სესხის წაშლა აკრძალულია");

            await _loanRepository.DeleteAsync(loan);
        }
    }
}