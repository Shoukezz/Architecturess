using System;
using System.Collections.Generic;
using Domain.Common;
using Domain.ValueObjects;

namespace Domain.Entities;

public class Book : Entity
{
    public string Title { get; private set; } = string.Empty;
    public int AuthorId { get; private set; }
    public ISBN ISBN { get; private set; } = null!;
    public int PublishedYear { get; private set; }
    public string Genre { get; private set; } = string.Empty;
    public int TotalCopies { get; private set; }
    public int AvailableCopies { get; private set; }
    
    public Author Author { get; private set; } = null!;
    public ICollection<Loan> Loans { get; private set; } = new List<Loan>();

    private Book() { } // For EF Core

    public static Book Create(string title, int authorId, string isbn, int publishedYear, string genre, int totalCopies)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be empty");

        if (publishedYear < 1000 || publishedYear > DateTime.Now.Year)
            throw new ArgumentException("Invalid published year");

        if (totalCopies < 0)
            throw new ArgumentException("Total copies cannot be negative");

        return new Book
        {
            Title = title,
            AuthorId = authorId,
            ISBN = ISBN.Create(isbn),
            PublishedYear = publishedYear,
            Genre = genre,
            TotalCopies = totalCopies,
            AvailableCopies = totalCopies
        };
    }

    public void UpdateDetails(string title, string genre)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be empty");

        Title = title;
        Genre = genre;
    }

    public void AddCopies(int count)
    {
        if (count <= 0)
            throw new ArgumentException("Count must be positive");

        TotalCopies += count;
        AvailableCopies += count;
    }

    public bool CanBeLoanedOut() => AvailableCopies > 0;

    public void LoanOut()
    {
        if (!CanBeLoanedOut())
            throw new InvalidOperationException("No copies available");

        AvailableCopies--;
    }

    public void ReturnCopy()
    {
        if (AvailableCopies >= TotalCopies)
            throw new InvalidOperationException("All copies are already returned");

        AvailableCopies++;
    }
}
