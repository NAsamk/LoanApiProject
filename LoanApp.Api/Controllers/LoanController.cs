using LoanApp.Application.DTOs;      // აქ არის შენი LoanCreateDto
using LoanApp.Application.Interfaces.Services; // აქ არის ILoanService
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;


namespace LoanApp.Api.Controllers
{
    [Authorize] // მოითხოვს ავტორიზაციას
    [Route("api/[controller]")]
    [ApiController]
    public class LoanController : ControllerBase
    {
        private readonly ILogger<LoanController> _logger;
        private readonly ILoanService _loanService;

        public LoanController(ILogger<LoanController> logger, ILoanService loanService)
        {
            _logger = logger;
            _loanService = loanService;
        }

        [HttpPost]
        // აქ სახელი შევცვალე შენი სტრუქტურის მიხედვით: LoanCreateDto
        public async Task<IActionResult> CreateLoan([FromBody] LoanCreateDto dto)
        {
            _logger.LogInformation("სესხის მოთხოვნა: თანხა {Amount}", dto.Amount);

            try
            {
                // User ID-ის წამოღება ტოკენიდან
                var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(userIdString))
                {
                    _logger.LogWarning("User ID ვერ მოიძებნა ტოკენში");
                    return Unauthorized();
                }

                var userId = int.Parse(userIdString);

                // სერვისის გამოძახება
                await _loanService.AddLoanAsync(userId, dto);

                _logger.LogInformation("სესხი დაემატა მომხმარებელს: {UserId}", userId);
                return StatusCode(201, "სესხის განაცხადი მიღებულია");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "შეცდომა სესხის დამატებისას");
                // თუ Global Exception Handling არ გაქვს, შეგიძლია დატოვო throw, 
                // ან დააბრუნო BadRequest(ex.Message);
                throw;
            }
        }
    }
}