using System;
using System.Collections.Generic;
using System.Linq;
using Domain.Common;
using Domain.ValueObjects;

namespace Domain.Entities;

public class Member : Entity
{
    public PersonName Name { get; private set; } = null!;
    public Email Email { get; private set; } = null!;
    public PhoneNumber PhoneNumber { get; private set; } = null!;
    public DateTime RegistrationDate { get; private set; }
    public bool IsActive { get; private set; }
    
    public ICollection<Loan> Loans { get; private set; } = new List<Loan>();

    private Member() { } // For EF Core

    public static Member Create(string firstName, string lastName, string email, string phoneNumber)
    {
        return new Member
        {
            Name = PersonName.Create(firstName, lastName),
            Email = Email.Create(email),
            PhoneNumber = PhoneNumber.Create(phoneNumber),
            RegistrationDate = DateTime.Now,
            IsActive = true
        };
    }

    public void UpdateContactInfo(string email, string phoneNumber)
    {
        Email = Email.Create(email);
        PhoneNumber = PhoneNumber.Create(phoneNumber);
    }

    public void Deactivate()
    {
        if (HasActiveLoans())
            throw new InvalidOperationException("Cannot deactivate member with active loans");

        IsActive = false;
    }

    public void Activate()
    {
        IsActive = true;
    }

    public bool HasActiveLoans()
    {
        return Loans.Any(l => !l.IsReturned);
    }

    public int ActiveLoansCount()
    {
        return Loans.Count(l => !l.IsReturned);
    }

    public bool CanBorrowMoreBooks(int maxLoansAllowed = 5)
    {
        return IsActive && ActiveLoansCount() < maxLoansAllowed;
    }
}
