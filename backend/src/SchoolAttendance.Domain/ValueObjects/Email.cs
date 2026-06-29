using SchoolAttendance.Domain.Common.Primitives;
using System.Text.RegularExpressions;

namespace SchoolAttendance.Domain.ValueObjects;

/// <summary>
/// Email value object. Enforces format validation and normalization at domain boundary.
/// </summary>
public sealed class Email : ValueObject
{
    private static readonly Regex EmailRegex = new(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase,
        TimeSpan.FromMilliseconds(250));

    private Email(string value) => Value = value;

    public string Value { get; }

    public static Email Create(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email cannot be empty.", nameof(email));

        var normalized = email.Trim().ToLowerInvariant();

        if (!EmailRegex.IsMatch(normalized))
            throw new ArgumentException($"'{email}' is not a valid email address.", nameof(email));

        return new Email(normalized);
    }

    public static implicit operator string(Email email) => email.Value;

    protected override IEnumerable<object?> GetAtomicValues()
    {
        yield return Value;
    }

    public override string ToString() => Value;
}
