using System;
using System.Collections.Generic;
using Domain.Common;
using Domain.ValueObjects;

namespace Domain.Entities;

public class Author : Entity
{
    public PersonName Name { get; private set; } = null!;
    public string Biography { get; private set; } = string.Empty;
    public DateTime BirthDate { get; private set; }
    
    public ICollection<Book> Books { get; private set; } = new List<Book>();

    private Author() { } // For EF Core

    public static Author Create(string firstName, string lastName, DateTime birthDate, string biography = "")
    {
        if (birthDate > DateTime.Now)
            throw new ArgumentException("Birth date cannot be in the future");

        return new Author
        {
            Name = PersonName.Create(firstName, lastName),
            BirthDate = birthDate,
            Biography = biography
        };
    }

    public void UpdateBiography(string biography)
    {
        Biography = biography ?? string.Empty;
    }

    public int Age => DateTime.Now.Year - BirthDate.Year;
}
