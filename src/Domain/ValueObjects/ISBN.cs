using System;
using System.Text.RegularExpressions;

namespace Domain.ValueObjects;

public class ISBN
{
    public string Value { get; private set; }

    private ISBN(string value)
    {
        Value = value;
    }

    public static ISBN Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("ISBN cannot be empty");

        var cleaned = value.Replace("-", "").Replace(" ", "");
        if (cleaned.Length != 10 && cleaned.Length != 13)
            throw new ArgumentException("ISBN must be 10 or 13 digits");

        if (!Regex.IsMatch(cleaned, @"^\d+$"))
            throw new ArgumentException("ISBN must contain only digits");

        return new ISBN(value);
    }

    public override string ToString() => Value;

    public override bool Equals(object? obj)
    {
        if (obj is ISBN other)
            return Value == other.Value;
        return false;
    }

    public override int GetHashCode() => Value.GetHashCode();
}
