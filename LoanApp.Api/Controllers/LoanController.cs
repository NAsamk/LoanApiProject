using LoanApp.Application.DTOs;
using LoanApp.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System;
using System.Threading.Tasks;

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

        // --- დამხმარე მეთოდი ID-ის უსაფრთხოდ ამოსაღებად ---
        private int GetUserId()
        {
            var idClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            // თუ ID არ არის ტოკენში, დაბრუნდეს გასაგები შეცდომა და არა "Crash"
            if (idClaim == null || string.IsNullOrEmpty(idClaim.Value))
            {
                throw new Exception("ავტორიზაციის შეცდომა: ტოკენი არ შეიცავს User ID-ს. გთხოვთ გაიაროთ Login თავიდან.");
            }

            return int.Parse(idClaim.Value);
        }
        // ----------------------------------------------------

        [HttpPost]
        public async Task<IActionResult> CreateLoan([FromBody] LoanCreateDto dto)
        {
            try
            {
                var userId = GetUserId(); // აქ ვიყენებთ ახალ მეთოდს
                await _loanService.AddLoanAsync(userId, dto);
                return StatusCode(201, "სესხის განაცხადი მიღებულია");
            }
            catch (Exception ex)
            {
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