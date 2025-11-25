using LoanApp.Application.DTOs;
using LoanApp.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace LoanApp.Api.Controllers
{
    [Authorize(Roles = "Accountant")] // მხოლოდ ბუღალტერს აქვს წვდომა
    [Route("api/[controller]")]
    [ApiController]
    public class AccountantController : ControllerBase
    {
        private readonly IAccountantService _service;

        public AccountantController(IAccountantService service)
        {
            _service = service;
        }

        [HttpGet("loans")]
        public async Task<IActionResult> GetAllLoans()
        {
            return Ok(await _service.GetAllLoansAsync());
        }

        [HttpPut("loans/{id}/status")]
        public async Task<IActionResult> ChangeStatus(int id, [FromBody] ChangeLoanStatusDto dto)
        {
            try
            {
                await _service.ChangeLoanStatusAsync(id, dto);
                return Ok("სესხის სტატუსი განახლდა");
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        [HttpPut("users/{id}/block")]
        public async Task<IActionResult> BlockUser(int id)
        {
            try
            {
                await _service.BlockUserAsync(id);
                return Ok("მომხმარებელი დაიბლოკა");
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        [HttpPut("users/{id}/unblock")]
        public async Task<IActionResult> UnblockUser(int id)
        {
            try
            {
                await _service.UnblockUserAsync(id);
                return Ok("მომხმარებელი განბლოკილია");
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        [HttpDelete("loans/{id}")]
        public async Task<IActionResult> DeleteLoan(int id)
        {
            try
            {
                await _service.DeleteLoanAsync(id);
                return Ok("სესხი წაიშალა");
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }
    }
}