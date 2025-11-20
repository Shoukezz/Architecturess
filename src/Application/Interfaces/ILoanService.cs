using Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Interfaces;

public interface ILoanService
{
    Task<IEnumerable<LoanDto>> GetAllLoansAsync();
    Task<LoanDto?> GetLoanByIdAsync(int id);
    Task<IEnumerable<LoanDto>> GetActiveLoansByMemberAsync(int memberId);
    Task<LoanDto> LoanBookAsync(int bookId, int memberId, int days);
    Task ReturnBookAsync(int loanId);
}
