using System;
using System.Text.RegularExpressions;

namespace Domain.ValueObjects;

public class PhoneNumber
{
    public string Value { get; private set; }

    private PhoneNumber(string value)
    {
        Value = value;
    }

    public static PhoneNumber Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Phone number cannot be empty");

        var cleaned = Regex.Replace(value, @"[^\d+]", "");
        if (!Regex.IsMatch(cleaned, @"^\+?\d{10,15}$"))
            throw new ArgumentException("Invalid phone number format");

        return new PhoneNumber(cleaned);
    }

    public override string ToString() => Value;

    public override bool Equals(object? obj)
    {
        if (obj is PhoneNumber other)
            return Value == other.Value;
        return false;
    }

    public override int GetHashCode() => Value.GetHashCode();
}
