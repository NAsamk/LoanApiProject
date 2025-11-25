using LoanApp.Application.DTOs;
using LoanApp.Application.Interfaces.Repositories;
using LoanApp.Application.Interfaces.Services;
using LoanApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LoanApp.Application.Services
{
    public class AccountantService : IAccountantService
    {
        private readonly ILoanRepository _loanRepo;
        private readonly IUserRepository _userRepo;

        public AccountantService(ILoanRepository loanRepo, IUserRepository userRepo)
        {
            _loanRepo = loanRepo;
            _userRepo = userRepo;
        }

        public async Task<List<Loan>> GetAllLoansAsync()
        {
            return await _loanRepo.GetAllAsync();
        }

        public async Task ChangeLoanStatusAsync(int loanId, ChangeLoanStatusDto dto)
        {
            var loan = await _loanRepo.GetByIdAsync(loanId);
            if (loan == null) throw new Exception("სესხი არ მოიძებნა");

            loan.Status = dto.Status;
            await _loanRepo.UpdateAsync(loan);
        }

        public async Task BlockUserAsync(int userId)
        {
            var user = await _userRepo.GetByIdAsync(userId);
            if (user == null) throw new Exception("მომხმარებელი არ მოიძებნა");

            user.IsBlocked = true;
            await _userRepo.UpdateAsync(user);
        }

        public async Task UnblockUserAsync(int userId)
        {
            var user = await _userRepo.GetByIdAsync(userId);
            if (user == null) throw new Exception("მომხმარებელი არ მოიძებნა");

            user.IsBlocked = false;
            await _userRepo.UpdateAsync(user);
        }

        public async Task DeleteLoanAsync(int loanId)
        {
            var loan = await _loanRepo.GetByIdAsync(loanId);
            if (loan == null) throw new Exception("სესხი არ მოიძებნა");

            await _loanRepo.DeleteAsync(loan);
        }
    }
}