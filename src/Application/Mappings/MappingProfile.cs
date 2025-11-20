using System;
using System.Linq;
using AutoMapper;
using Application.DTOs.Author;
using Application.DTOs.Book;
using Application.DTOs.Loan;
using Application.DTOs.Member;
using Domain.Entities;

namespace Application.Mappings;

/// <summary>
/// Профіль AutoMapper для налаштування маппінгу між DDD сутностями з ValueObjects та плоскими DTO
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        ConfigureBookMappings();
        ConfigureMemberMappings();
        ConfigureAuthorMappings();
        ConfigureLoanMappings();
    }

    /// <summary>
    /// Налаштування маппінгу для Book
    /// </summary>
    private void ConfigureBookMappings()
    {
        // Book -> BookDto (читання)
        CreateMap<Book, BookDto>()
            .ForMember(dest => dest.ISBN,
                opt => opt.MapFrom(src => src.ISBN.Value))
            .ForMember(dest => dest.AuthorName,
                opt => opt.MapFrom(src => src.Author != null 
                    ? src.Author.Name.FullName
                    : string.Empty));

        // CreateBookDto -> Book (створення)
        // ВАЖЛИВО: Використовуємо Factory Method з Domain
        CreateMap<CreateBookDto, Book>()
            .ConstructUsing(dto => Book.Create(
                dto.Title,
                dto.AuthorId,
                dto.ISBN,
                dto.PublishedYear,
                dto.Genre,
                dto.TotalCopies
            ));

        // UpdateBookDto -> Book (оновлення)
        CreateMap<UpdateBookDto, Book>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.ISBN, opt => opt.Ignore())
            .ForMember(dest => dest.PublishedYear, opt => opt.Ignore())
            .ForMember(dest => dest.AuthorId, opt => opt.Ignore())
            .ForMember(dest => dest.Author, opt => opt.Ignore())
            .ForMember(dest => dest.TotalCopies, opt => opt.Ignore())
            .ForMember(dest => dest.AvailableCopies, opt => opt.Ignore())
            .ForMember(dest => dest.Loans, opt => opt.Ignore())
            .AfterMap((dto, book) =>
            {
                // Використовуємо метод домену для оновлення
                book.UpdateDetails(dto.Title, dto.Genre);
            });
    }

    /// <summary>
    /// Налаштування маппінгу для Member
    /// </summary>
    private void ConfigureMemberMappings()
    {
        // Member -> MemberDto (читання)
        CreateMap<Member, MemberDto>()
            .ForMember(dest => dest.FullName,
                opt => opt.MapFrom(src => src.Name.FullName))
            .ForMember(dest => dest.Email,
                opt => opt.MapFrom(src => src.Email.Value))
            .ForMember(dest => dest.PhoneNumber,
                opt => opt.MapFrom(src => src.PhoneNumber.Value))
            .ForMember(dest => dest.MembershipDate,
                opt => opt.MapFrom(src => src.RegistrationDate));

        // CreateMemberDto -> Member (створення)
        CreateMap<CreateMemberDto, Member>()
            .ConstructUsing(dto => Member.Create(
                dto.FirstName,
                dto.LastName,
                dto.Email,
                dto.PhoneNumber
            ));

        // UpdateMemberDto -> Member (оновлення)
        CreateMap<UpdateMemberDto, Member>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.RegistrationDate, opt => opt.Ignore())
            .ForMember(dest => dest.Loans, opt => opt.Ignore())
            .ForMember(dest => dest.Name, opt => opt.Ignore())
            .ForMember(dest => dest.Email, opt => opt.Ignore())
            .ForMember(dest => dest.PhoneNumber, opt => opt.Ignore())
            .AfterMap((dto, member) =>
            {
                // Оновлюємо контактну інформацію через метод домену
                member.UpdateContactInfo(dto.Email, dto.PhoneNumber);
                
                // Оновлюємо статус активності
                if (dto.IsActive && !member.IsActive)
                {
                    member.Activate();
                }
                else if (!dto.IsActive && member.IsActive)
                {
                    try
                    {
                        member.Deactivate();
                    }
                    catch (InvalidOperationException)
                    {
                        // Ігноруємо помилку якщо є активні позики
                    }
                }
            });
    }

    /// <summary>
    /// Налаштування маппінгу для Author
    /// </summary>
    private void ConfigureAuthorMappings()
    {
        // Author -> AuthorDto (читання)
        CreateMap<Author, AuthorDto>()
            .ForMember(dest => dest.FullName,
                opt => opt.MapFrom(src => src.Name.FullName))
            .ForMember(dest => dest.FirstName,
                opt => opt.MapFrom(src => src.Name.FirstName))
            .ForMember(dest => dest.LastName,
                opt => opt.MapFrom(src => src.Name.LastName))
            .ForMember(dest => dest.Age,
                opt => opt.MapFrom(src => src.Age))
            .ForMember(dest => dest.BooksCount,
                opt => opt.MapFrom(src => src.Books != null ? src.Books.Count : 0));

        // CreateAuthorDto -> Author (створення)
        CreateMap<CreateAuthorDto, Author>()
            .ConstructUsing(dto => Author.Create(
                dto.FirstName,
                dto.LastName,
                dto.BirthDate,
                dto.Biography ?? string.Empty
            ));

        // UpdateAuthorDto -> Author (оновлення)
        CreateMap<UpdateAuthorDto, Author>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.BirthDate, opt => opt.Ignore())
            .ForMember(dest => dest.Books, opt => opt.Ignore())
            .ForMember(dest => dest.Name, opt => opt.Ignore())
            .AfterMap((dto, author) =>
            {
                // Оновлюємо біографію через метод домену
                author.UpdateBiography(dto.Biography ?? string.Empty);
            });
    }

    /// <summary>
    /// Налаштування маппінгу для Loan
    /// </summary>
    private void ConfigureLoanMappings()
    {
        // Loan -> LoanDto (читання)
        CreateMap<Loan, LoanDto>()
            .ForMember(dest => dest.LoanDate,
                opt => opt.MapFrom(src => src.Period.StartDate))
            .ForMember(dest => dest.DueDate,
                opt => opt.MapFrom(src => src.Period.EndDate))
            .ForMember(dest => dest.BookTitle,
                opt => opt.MapFrom(src => src.Book != null ? src.Book.Title : string.Empty))
            .ForMember(dest => dest.BookISBN,
                opt => opt.MapFrom(src => src.Book != null ? src.Book.ISBN.Value : string.Empty))
            .ForMember(dest => dest.MemberName,
                opt => opt.MapFrom(src => src.Member != null 
                    ? src.Member.Name.FullName
                    : string.Empty))
            .ForMember(dest => dest.MemberEmail,
                opt => opt.MapFrom(src => src.Member != null ? src.Member.Email.Value : string.Empty))
            .ForMember(dest => dest.IsOverdue,
                opt => opt.MapFrom(src => !src.IsReturned && src.Period.EndDate < DateTime.UtcNow))
            .ForMember(dest => dest.DaysOverdue,
                opt => opt.MapFrom(src => src.DaysOverdue()));

        // CreateLoanDto -> Loan
        // ВАЖЛИВО: Loan має складну бізнес-логіку, краще створювати через Domain Service
        // Тут лише базовий маппінг для довідки
        CreateMap<CreateLoanDto, Loan>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.BookId, opt => opt.MapFrom(src => src.BookId))
            .ForMember(dest => dest.MemberId, opt => opt.MapFrom(src => src.MemberId))
            .ForMember(dest => dest.Period, opt => opt.Ignore())
            .ForMember(dest => dest.ReturnDate, opt => opt.Ignore())
            .ForMember(dest => dest.IsReturned, opt => opt.Ignore())
            .ForMember(dest => dest.Book, opt => opt.Ignore())
            .ForMember(dest => dest.Member, opt => opt.Ignore());
    }
}
