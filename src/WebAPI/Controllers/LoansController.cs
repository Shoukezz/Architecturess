using System;
using Application.DTOs;
using Application.Services;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LoansController : ControllerBase
{
    private readonly LoanService _loanService;
    private readonly BookLoanService _bookLoanService;

    public LoansController(LoanService loanService, BookLoanService bookLoanService)
    {
        _loanService = loanService;
        _bookLoanService = bookLoanService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<LoanDto>>> GetAll()
    {
        var loans = await _loanService.GetAllLoansAsync();
        return Ok(loans);
    }

    [HttpGet("active")]
    public async Task<ActionResult<IEnumerable<LoanDto>>> GetActive()
    {
        var loans = await _loanService.GetActiveLoansAsync();
        return Ok(loans);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<LoanDto>> GetById(int id)
    {
        var loan = await _loanService.GetLoanByIdAsync(id);
        if (loan == null)
            return NotFound();
        return Ok(loan);
    }

    [HttpPost]
    public async Task<ActionResult<LoanDto>> Create([FromBody] CreateLoanRequest request)
    {
        var loan = await _loanService.CreateLoanAsync(request.BookId, request.MemberId);
        return CreatedAtAction(nameof(GetById), new { id = loan.Id }, loan);
    }

    [HttpPut("{id}/return")]
    public async Task<IActionResult> ReturnBook(int id)
    {
        await _loanService.ReturnBookAsync(id);
        return NoContent();
    }

    // ============================================
    // Unit of Work Demo Endpoints
    // ============================================

    /// <summary>
    /// Видати книгу користувачу (Unit of Work Demo)
    /// Демонструє транзакційність через Unit of Work
    /// </summary>
    [HttpPost("uow/loan-out")]
    public async Task<ActionResult<LoanDto>> LoanOutUoW([FromBody] LoanOutRequest request)
    {
        try
        {
            var loan = await _bookLoanService.LoanOutAsync(
                request.BookId,
                request.MemberId,
                request.DueDate
            );

            // Повертаємо LoanDto через LoanService
            var loanDto = await _loanService.GetLoanByIdAsync(loan.Id);

            return CreatedAtAction(nameof(GetById), 
                new { id = loan.Id }, 
                loanDto);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Повернути книгу (Unit of Work Demo)
    /// </summary>
    [HttpPost("uow/{loanId}/return")]
    public async Task<ActionResult<LoanDto>> ReturnBookUoW(int loanId)
    {
        try
        {
            await _bookLoanService.ReturnBookAsync(loanId);
            var loanDto = await _loanService.GetLoanByIdAsync(loanId);
            return Ok(loanDto);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Отримати активні позики члена (Unit of Work Demo)
    /// </summary>
    [HttpGet("uow/member/{memberId}/active")]
    public async Task<ActionResult<IEnumerable<LoanDto>>> GetActiveLoansByMemberUoW(int memberId)
    {
        try
        {
            var loans = await _bookLoanService.GetActiveLoansByMemberAsync(memberId);
            // Конвертуємо в DTO
            var loanDtos = new List<LoanDto>();
            foreach (var loan in loans)
            {
                var dto = await _loanService.GetLoanByIdAsync(loan.Id);
                if (dto != null) loanDtos.Add(dto);
            }
            return Ok(loanDtos);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Отримати прострочені позики (Unit of Work Demo)
    /// </summary>
    [HttpGet("uow/overdue")]
    public async Task<ActionResult<IEnumerable<LoanDto>>> GetOverdueLoansUoW()
    {
        var loans = await _bookLoanService.GetOverdueLoansAsync();
        // Конвертуємо в DTO
        var loanDtos = new List<LoanDto>();
        foreach (var loan in loans)
        {
            var dto = await _loanService.GetLoanByIdAsync(loan.Id);
            if (dto != null) loanDtos.Add(dto);
        }
        return Ok(loanDtos);
    }
}

public class CreateLoanRequest
{
    public int BookId { get; set; }
    public int MemberId { get; set; }
}

/// <summary>
/// DTO для запиту на видачу книги через Unit of Work
/// </summary>
public class LoanOutRequest
{
    public int BookId { get; set; }
    public int MemberId { get; set; }
    public DateTime DueDate { get; set; }
}
