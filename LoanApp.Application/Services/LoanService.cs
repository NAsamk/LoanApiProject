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
        private readonly IUserRepository _userRepo;

        public LoanService(ILoanRepository loanRepository, IUserRepository userRepo)
        {
            _loanRepository = loanRepository;
            _userRepo = userRepo;
        }

        public async Task AddLoanAsync(int userId, LoanCreateDto dto)
        {
            var user = await _userRepo.GetByIdAsync(userId);

            if (user == null) throw new Exception("მომხმარებელი არ მოიძებნა");
            if (user.IsBlocked) throw new Exception("მომხმარებელი დაბლოკილია");

            if (!Enum.TryParse(dto.Currency, out Currency currencyEnum))
                throw new Exception("არასწორი ვალუტა");

            var loan = new Loan
            {
                Amount = dto.Amount,
                PeriodMonths = dto.PeriodMonths,
                LoanType = dto.LoanType,
                Currency = currencyEnum,
                Status = LoanStatus.Processing,
                UserId = userId,
                CreatedAt = DateTime.UtcNow
            };

            await _loanRepository.AddAsync(loan);
        }

        public async Task<List<Loan>> GetUserLoansAsync(int userId)
        {
            return await _loanRepository.GetLoansByUserIdAsync(userId);
        }

        // --- ახალი ლოგიკა: განახლება ---
        public async Task UpdateLoanAsync(int userId, int loanId, LoanUpdateDto dto)
        {
            var loan = await _loanRepository.GetByIdAsync(loanId);

            if (loan == null) throw new Exception("სესხი არ მოიძებნა");

            // 1. ვისია სესხი?
            if (loan.UserId != userId) throw new Exception("თქვენ არ გაქვთ სხვისი სესხის რედაქტირების უფლება!");

            // 2. რა სტატუსია?
            if (loan.Status != LoanStatus.Processing) throw new Exception("სესხის რედაქტირება შეუძლებელია, რადგან ის უკვე დამუშავდა.");

            if (!Enum.TryParse(dto.Currency, out Currency currencyEnum))
                throw new Exception("არასწორი ვალუტა");

            // მონაცემების შეცვლა
            loan.Amount = dto.Amount;
            loan.PeriodMonths = dto.PeriodMonths;
            loan.Currency = currencyEnum;
            loan.LoanType = dto.LoanType;

            await _loanRepository.UpdateAsync(loan);
        }

        // --- ახალი ლოგიკა: წაშლა ---
        public async Task DeleteLoanAsync(int userId, int loanId)
        {
            var loan = await _loanRepository.GetByIdAsync(loanId);

            if (loan == null) throw new Exception("სესხი არ მოიძებნა");

            if (loan.UserId != userId) throw new Exception("თქვენ არ გაქვთ სხვისი სესხის წაშლის უფლება!");

            if (loan.Status != LoanStatus.Processing) throw new Exception("სესხის წაშლა შეუძლებელია, რადგან ის უკვე დამუშავდა.");

            await _loanRepository.DeleteAsync(loan);
        }
    }
}