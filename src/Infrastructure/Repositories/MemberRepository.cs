using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Repositories;

/// <summary>
/// Репозиторій для роботи з членами бібліотеки
/// Успадковує базову функціональність з Repository<Member> та додає специфічні методи
/// </summary>
public class MemberRepository : Repository<Member>, IMemberRepository
{
    public MemberRepository(LibraryContext context) : base(context)
    {
    }

    // Перевизначаємо GetByIdAsync для включення пов'язаних даних
    public override async Task<Member?> GetByIdAsync(int id)
    {
        return await _dbSet
            .Include(m => m.Loans)
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task<Member?> GetByEmailAsync(string email)
    {
        return await _dbSet
            .FirstOrDefaultAsync(m => m.Email.Value == email);
    }

    public async Task<IEnumerable<Member>> GetActiveMembersAsync()
    {
        return await _dbSet
            .Where(m => m.IsActive)
            .ToListAsync();
    }

    // Базові CRUD методи успадковані з Repository<Member>:
    // - GetAllAsync()
    // - AddAsync(Member member)
    // - UpdateAsync(Member member)
    // - DeleteAsync(int id)
}
