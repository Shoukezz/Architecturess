using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;
using Enyim.Caching;

namespace Application.Services;

/// <summary>
/// Сервіс для управління книгами з підтримкою розподіленого кешування через Memcached
/// Демонструє патерн Cache-Aside для оптимізації запитів на читання
/// </summary>
public class BookService
{
    private readonly IBookRepository _bookRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICustomLogger _logger;
    private readonly IMemcachedClient _memcachedClient;

    // Ключі для кешування
    private const string BooksCacheKey = "books_list";
    private const string BookCacheKeyPrefix = "book_";
    
    // Налаштування часу життя кешу (в секундах)
    private const int CacheExpirationSeconds = 600; // 10 хвилин

    public BookService(
        IBookRepository bookRepository,
        IUnitOfWork unitOfWork,
        ICustomLogger logger,
        IMemcachedClient memcachedClient)
    {
        _bookRepository = bookRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
        _memcachedClient = memcachedClient;
    }

    /// <summary>
    /// Отримати всі книги з використанням розподіленого кешування (Cache-Aside Pattern)
    /// </summary>
    public async Task<IEnumerable<BookDto>> GetAllBooksAsync()
    {
        _logger.Log("Спроба отримати список книг з Memcached");

        try
        {
            // Крок 1: Спробувати отримати дані з розподіленого кешу (кешуємо DTO, не Entity!)
            var cachedResult = await _memcachedClient.GetAsync<List<BookDto>>(BooksCacheKey);

            if (cachedResult.Success && cachedResult.Value != null)
            {
                _logger.Log($"✓ Список книг отримано з Memcached. Кількість: {cachedResult.Value.Count}");
                return cachedResult.Value;
            }

            // Крок 2: Даних немає в кеші - отримати з бази даних
            _logger.Log("⚠ Даних немає в Memcached. Завантаження з бази даних...");
            var books = await _bookRepository.GetAllAsync();
            var bookDtos = books.Select(MapToDto).ToList();

            // Крок 3: Зберегти DTO в розподілений кеш (не Entity!)
            var setResult = await _memcachedClient.SetAsync(BooksCacheKey, bookDtos, CacheExpirationSeconds);

            if (setResult)
            {
                _logger.Log($"✓ Список книг (DTO) збережено в Memcached. Кількість: {bookDtos.Count}. Термін дії: {CacheExpirationSeconds / 60} хв");
            }
            else
            {
                _logger.Log("⚠ Не вдалося зберегти дані в Memcached");
            }

            return bookDtos;
        }
        catch (Exception ex)
        {
            _logger.Log($"✗ Помилка при роботі з Memcached: {ex.Message}. Завантаження безпосередньо з БД");
            var books = await _bookRepository.GetAllAsync();
            return books.Select(MapToDto);
        }
    }

    /// <summary>
    /// Отримати книгу за ID з розподіленого кешування
    /// </summary>
    public async Task<BookDto?> GetBookByIdAsync(int id)
    {
        _logger.Log($"Спроба отримати книгу з ID: {id}");

        var cacheKey = $"{BookCacheKeyPrefix}{id}";

        try
        {
            // Спроба отримати з Memcached (DTO, не Entity!)
            var cachedResult = await _memcachedClient.GetAsync<BookDto>(cacheKey);

            if (cachedResult.Success && cachedResult.Value != null)
            {
                _logger.Log($"✓ Книга з ID {id} отримана з Memcached");
                return cachedResult.Value;
            }

            // Отримання з бази даних
            _logger.Log($"⚠ Книга з ID {id} не знайдена в Memcached. Завантаження з БД...");
            var book = await _bookRepository.GetByIdAsync(id);

            if (book != null)
            {
                var bookDto = MapToDto(book);
                // Зберегти DTO в Memcached (не Entity!)
                await _memcachedClient.SetAsync(cacheKey, bookDto, CacheExpirationSeconds);
                _logger.Log($"✓ Книга '{book.Title}' (DTO) збережена в Memcached");
                return bookDto;
            }

            return null;
        }
        catch (Exception ex)
        {
            _logger.Log($"✗ Помилка Memcached: {ex.Message}. Завантаження з БД");
            var book = await _bookRepository.GetByIdAsync(id);
            return book != null ? MapToDto(book) : null;
        }
    }

    /// <summary>
    /// Отримати доступні книги з кешуванням
    /// </summary>
    public async Task<IEnumerable<BookDto>> GetAvailableBooksAsync()
    {
        _logger.Log("Отримання доступних книг");

        const string cacheKey = "books_available";

        try
        {
            var cachedResult = await _memcachedClient.GetAsync<IEnumerable<Book>>(cacheKey);

            if (cachedResult.Success && cachedResult.Value != null)
            {
                _logger.Log($"✓ Доступні книги отримано з Memcached");
                return cachedResult.Value.Select(MapToDto);
            }

            var books = await _bookRepository.GetAvailableBooksAsync();

            // Коротший термін для доступності (5 хвилин)
            await _memcachedClient.SetAsync(cacheKey, books, 300);
            _logger.Log($"✓ Доступні книги збережено в Memcached. Кількість: {books.Count()}");

            return books.Select(MapToDto);
        }
        catch (Exception ex)
        {
            _logger.Log($"✗ Помилка Memcached: {ex.Message}");
            var books = await _bookRepository.GetAvailableBooksAsync();
            return books.Select(MapToDto);
        }
    }

    /// <summary>
    /// Створити нову книгу з інвалідацією розподіленого кешу
    /// </summary>
    public async Task<BookDto> CreateBookAsync(BookDto bookDto)
    {
        _logger.Log($"Створення нової книги: '{bookDto.Title}'");

        var book = Book.Create(
            bookDto.Title,
            bookDto.AuthorId,
            bookDto.ISBN,
            bookDto.PublishedYear,
            bookDto.Genre,
            bookDto.TotalCopies
        );
        
        var createdBook = await _bookRepository.AddAsync(book);

        // Інвалідація розподіленого кешу
        await InvalidateBooksCache();
        _logger.Log($"✓ Книга '{bookDto.Title}' створена успішно. Memcached кеш очищено.");

        return MapToDto(createdBook);
    }

    /// <summary>
    /// Оновити книгу з інвалідацією розподіленого кешу
    /// </summary>
    public async Task UpdateBookAsync(int id, string title, string genre)
    {
        _logger.Log($"Оновлення книги з ID: {id}");

        var book = await _bookRepository.GetByIdAsync(id);
        if (book == null)
        {
            _logger.Log($"✗ Помилка: Книга з ID {id} не знайдена");
            throw new Exception("Book not found");
        }

        book.UpdateDetails(title, genre);
        await _bookRepository.UpdateAsync(book);

        // Інвалідація розподіленого кешу
        await InvalidateBooksCache();
        await InvalidateBookCache(id);
        _logger.Log($"✓ Книга з ID {id} оновлена успішно. Memcached кеш очищено.");
    }

    public async Task AddCopiesAsync(int id, int count)
    {
        _logger.Log($"Додавання {count} примірників до книги з ID: {id}");

        var book = await _bookRepository.GetByIdAsync(id);
        if (book == null)
        {
            _logger.Log($"✗ Помилка: Книга з ID {id} не знайдена");
            throw new Exception("Book not found");
        }

        book.AddCopies(count);
        await _bookRepository.UpdateAsync(book);

        // Інвалідація кешу після зміни кількості
        await InvalidateBooksCache();
        await InvalidateBookCache(id);
        _logger.Log($"✓ Додано {count} примірників. Memcached кеш очищено.");
    }

    /// <summary>
    /// Видалити книгу з інвалідацією розподіленого кешу
    /// </summary>
    public async Task DeleteBookAsync(int id)
    {
        _logger.Log($"Видалення книги з ID: {id}");

        var book = await _bookRepository.GetByIdAsync(id);
        if (book == null)
        {
            _logger.Log($"✗ Помилка: Книга з ID {id} не знайдена");
            throw new Exception("Book not found");
        }

        await _bookRepository.DeleteAsync(id);

        // Інвалідація всіх пов'язаних кешів у Memcached
        await InvalidateBooksCache();
        await InvalidateBookCache(id);
        _logger.Log($"✓ Книга з ID {id} видалена успішно. Memcached кеш очищено.");
    }

    /// <summary>
    /// Очистити кеш списку книг у Memcached
    /// </summary>
    private async Task InvalidateBooksCache()
    {
        try
        {
            await _memcachedClient.RemoveAsync(BooksCacheKey);
            await _memcachedClient.RemoveAsync("books_available");
            _logger.Log("⚠ Memcached кеш списків книг очищено (invalidation)");
        }
        catch (Exception ex)
        {
            _logger.Log($"⚠ Помилка при очищенні Memcached: {ex.Message}");
        }
    }

    /// <summary>
    /// Очистити кеш конкретної книги у Memcached
    /// </summary>
    private async Task InvalidateBookCache(int bookId)
    {
        try
        {
            var cacheKey = $"{BookCacheKeyPrefix}{bookId}";
            await _memcachedClient.RemoveAsync(cacheKey);
            _logger.Log($"⚠ Memcached кеш книги з ID {bookId} очищено");
        }
        catch (Exception ex)
        {
            _logger.Log($"⚠ Помилка при очищенні Memcached для книги {bookId}: {ex.Message}");
        }
    }

    /// <summary>
    /// Очистити весь кеш книг у Memcached (для адміністративних цілей)
    /// </summary>
    public async Task ClearAllCacheAsync()
    {
        await InvalidateBooksCache();
        _logger.Log("⚠ Весь Memcached кеш книг очищено повністю");
    }

    private static BookDto MapToDto(Book book) => new()
    {
        Id = book.Id,
        Title = book.Title,
        AuthorId = book.AuthorId,
        AuthorName = book.Author != null ? book.Author.Name.FullName : "",
        ISBN = book.ISBN.Value,
        PublishedYear = book.PublishedYear,
        Genre = book.Genre,
        TotalCopies = book.TotalCopies,
        AvailableCopies = book.AvailableCopies
    };
}
