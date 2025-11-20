using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Services;

public class AuthorService
{
    private readonly IAuthorRepository _authorRepository;

    public AuthorService(IAuthorRepository authorRepository)
    {
        _authorRepository = authorRepository;
    }

    public async Task<IEnumerable<AuthorDto>> GetAllAuthorsAsync()
    {
        var authors = await _authorRepository.GetAllAsync();
        return authors.Select(MapToDto);
    }

    public async Task<AuthorDto?> GetAuthorByIdAsync(int id)
    {
        var author = await _authorRepository.GetByIdAsync(id);
        return author != null ? MapToDto(author) : null;
    }

    public async Task<AuthorDto> CreateAuthorAsync(AuthorDto authorDto)
    {
        var author = Author.Create(
            authorDto.FirstName,
            authorDto.LastName,
            authorDto.BirthDate,
            authorDto.Biography
        );
        
        var createdAuthor = await _authorRepository.AddAsync(author);
        return MapToDto(createdAuthor);
    }

    public async Task UpdateAuthorAsync(int id, string biography)
    {
        var author = await _authorRepository.GetByIdAsync(id);
        if (author == null)
            throw new System.Exception("Author not found");

        author.UpdateBiography(biography);
        await _authorRepository.UpdateAsync(author);
    }

    public async Task DeleteAuthorAsync(int id)
    {
        await _authorRepository.DeleteAsync(id);
    }

    private static AuthorDto MapToDto(Author author) => new()
    {
        Id = author.Id,
        FirstName = author.Name.FirstName,
        LastName = author.Name.LastName,
        Biography = author.Biography,
        BirthDate = author.BirthDate
    };
}
