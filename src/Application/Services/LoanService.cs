using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Services;

public class LoanService
{
    private readonly ILoanRepository _loanRepository;
    private readonly IBookRepository _bookRepository;
    private readonly IMemberRepository _memberRepository;
    private readonly LoanDomainService _loanDomainService;

    public LoanService(
        ILoanRepository loanRepository, 
        IBookRepository bookRepository,
        IMemberRepository memberRepository,
        LoanDomainService loanDomainService)
    {
        _loanRepository = loanRepository;
        _bookRepository = bookRepository;
        _memberRepository = memberRepository;
        _loanDomainService = loanDomainService;
    }

    public async Task<IEnumerable<LoanDto>> GetAllLoansAsync()
    {
        var loans = await _loanRepository.GetAllAsync();
        return loans.Select(MapToDto);
    }

    public async Task<LoanDto?> GetLoanByIdAsync(int id)
    {
        var loan = await _loanRepository.GetByIdAsync(id);
        return loan != null ? MapToDto(loan) : null;
    }

    public async Task<IEnumerable<LoanDto>> GetActiveLoansAsync()
    {
        var loans = await _loanRepository.GetActiveLoansAsync();
        return loans.Select(MapToDto);
    }

    public async Task<IEnumerable<LoanDto>> GetActiveLoansByMemberAsync(int memberId)
    {
        var loans = await _loanRepository.GetActiveLoansAsync();
        return loans.Where(l => l.MemberId == memberId).Select(MapToDto);
    }

    public async Task<LoanDto> LoanBookAsync(int bookId, int memberId, int days)
    {
        return await CreateLoanAsync(bookId, memberId, days);
    }

    public async Task<LoanDto> CreateLoanAsync(int bookId, int memberId, int durationInDays = 14)
    {
        var book = await _bookRepository.GetByIdAsync(bookId);
        if (book == null)
            throw new Exception("Book not found");

        var member = await _memberRepository.GetByIdAsync(memberId);
        if (member == null)
            throw new Exception("Member not found");

        var loan = _loanDomainService.CreateLoan(book, member, durationInDays);
        
        await _bookRepository.UpdateAsync(book);
        var createdLoan = await _loanRepository.AddAsync(loan);
        
        return MapToDto(createdLoan);
    }

    public async Task ReturnBookAsync(int loanId)
    {
        var loan = await _loanRepository.GetByIdAsync(loanId);
        if (loan == null)
            throw new Exception("Loan not found");

        _loanDomainService.ReturnBook(loan);
        
        await _loanRepository.UpdateAsync(loan);
        await _bookRepository.UpdateAsync(loan.Book);
    }

    public async Task<decimal> CalculateMemberFinesAsync(int memberId, decimal finePerDay = 5m)
    {
        var member = await _memberRepository.GetByIdAsync(memberId);
        if (member == null)
            throw new Exception("Member not found");

        return _loanDomainService.CalculateTotalFines(member, finePerDay);
    }

    private static LoanDto MapToDto(Loan loan) => new()
    {
        Id = loan.Id,
        BookId = loan.BookId,
        BookTitle = loan.Book?.Title ?? "",
        MemberId = loan.MemberId,
        MemberName = loan.Member?.Name.FullName ?? "",
        LoanDate = loan.Period.StartDate,
        DueDate = loan.Period.EndDate,
        ReturnDate = loan.ReturnDate,
        IsReturned = loan.IsReturned
    };
}
