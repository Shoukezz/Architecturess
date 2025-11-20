using Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Interfaces;

public interface IBookService
{
    Task<IEnumerable<BookDto>> GetAllBooksAsync();
    Task<BookDto?> GetBookByIdAsync(int id);
    Task<IEnumerable<BookDto>> GetAvailableBooksAsync();
    Task<BookDto> CreateBookAsync(BookDto bookDto);
    Task UpdateBookAsync(int id, string title, string genre);
    Task AddCopiesAsync(int id, int count);
    Task DeleteBookAsync(int id);
}
