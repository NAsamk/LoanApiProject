using LoanApp.Application.DTOs;
using LoanApp.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System;
using System.Threading.Tasks;
using System.Linq; // <--- ეს აუცილებელია LINQ-ისთვის

namespace LoanApp.Api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class LoanController : ControllerBase
    {
        private readonly ILoanService _loanService;

        public LoanController(ILoanService loanService)
        {
            _loanService = loanService;
        }

        // --- განახლებული, "ჭკვიანი" მეთოდი ---
        private int GetUserId()
        {
            // 1. ვამოწმებთ მომხმარებელს აქვს თუ არა Claim-ები საერთოდ
            if (User.Claims == null || !User.Claims.Any())
            {
                throw new Exception("ტოკენი ვალიდურია, მაგრამ ის ცარიელია (არ აქვს Claim-ები).");
            }

            // 2. ვეძებთ ID-ს ყველა შესაძლო სახელით (რომ არ აგვერიოს)
            var idClaim = User.Claims.FirstOrDefault(c =>
                c.Type == ClaimTypes.NameIdentifier ||
                c.Type == "nameid" ||
                c.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier");

            // 3. თუ მაინც ვერ ვიპოვეთ, ვაბრუნებთ დეტალურ შეცდომას
            if (idClaim == null || string.IsNullOrEmpty(idClaim.Value))
            {
                // ვბეჭდავთ რა Claim-ები გვაქვს, რომ დავინახოთ პრობლემა
                var existingClaims = string.Join(", ", User.Claims.Select(c => $"{c.Type}"));
                throw new Exception($"ტოკენში ID ვერ მოიძებნა. ნაპოვნი გასაღებები: [{existingClaims}]");
            }

            return int.Parse(idClaim.Value);
        }
        // --------------------------------------

        [HttpPost]
        public async Task<IActionResult> CreateLoan([FromBody] LoanCreateDto dto)
        {
            try
            {
                var userId = GetUserId();
                await _loanService.AddLoanAsync(userId, dto);
                return StatusCode(201, "სესხის განაცხადი მიღებულია");
            }
            catch (Exception ex)
            {
                // 400 Bad Request დაბრუნდება შეცდომის ტექსტით
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("my-loans")]
        public async Task<IActionResult> GetMyLoans()
        {
            try
            {
                var userId = GetUserId();
                var loans = await _loanService.GetUserLoansAsync(userId);
                return Ok(loans);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateLoan(int id, [FromBody] LoanUpdateDto dto)
        {
            try
            {
                var userId = GetUserId();
                await _loanService.UpdateLoanAsync(userId, id, dto);
                return Ok("სესხი წარმატებით განახლდა");
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLoan(int id)
        {
            try
            {
                var userId = GetUserId();
                await _loanService.DeleteLoanAsync(userId, id);
                return Ok("სესხი წარმატებით წაიშალა");
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}