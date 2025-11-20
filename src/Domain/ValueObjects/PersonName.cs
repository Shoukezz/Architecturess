using System;

namespace Domain.ValueObjects;

public class PersonName
{
    public string FirstName { get; private set; }
    public string LastName { get; private set; }

    private PersonName(string firstName, string lastName)
    {
        FirstName = firstName;
        LastName = lastName;
    }

    public static PersonName Create(string firstName, string lastName)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("First name cannot be empty");
        
        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Last name cannot be empty");

        return new PersonName(firstName.Trim(), lastName.Trim());
    }

    public string FullName => $"{FirstName} {LastName}";

    public override string ToString() => FullName;

    public override bool Equals(object? obj)
    {
        if (obj is PersonName other)
            return FirstName == other.FirstName && LastName == other.LastName;
        return false;
    }

    public override int GetHashCode() => HashCode.Combine(FirstName, LastName);
}
