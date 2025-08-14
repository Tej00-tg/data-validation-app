// File: ValidatorLib/CustomerValidator.cs
using System.Text.RegularExpressions;   // We use Regex for email/phone validation patterns.

namespace ValidatorLib                   // Same namespace as ValidationResult.
{
    public static class CustomerValidator // Static class because we don't need instance state.
    {
        // Pre-compiled email regex (simplified RFC 5322-style). Good balance of strictness & practicality.
        private static readonly Regex EmailRegex = new Regex(
            @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        // US phone pattern examples accepted: (123) 456-7890, 123-456-7890, 1234567890, 123.456.7890
        // You can fine-tune for your target market.
        private static readonly Regex UsPhoneRegex = new Regex(
            @"^\s*(?:\(\d{3}\)|\d{3})[-.\s]?\d{3}[-.\s]?\d{4}\s*$",
            RegexOptions.Compiled);

        // Validates email using the compiled regex above.
        public static ValidationResult ValidateEmail(string email)
        {
            // Null/empty guard to avoid regex on null.
            if (string.IsNullOrWhiteSpace(email))
                return ValidationResult.Fail("Email is required.");

            // Test against the regex; return success/failure accordingly.
            return EmailRegex.IsMatch(email)
                ? ValidationResult.Success("Email is valid")
                : ValidationResult.Fail("Email format is invalid.");
        }

        // Validates a (US-style) phone number with flexibility around separators/formatting.
        public static ValidationResult ValidatePhoneNumber(string phoneNumber)
        {
            // Null/empty guard to avoid regex on null.
            if (string.IsNullOrWhiteSpace(phoneNumber))
                return ValidationResult.Fail("Phone number is required.");

            // Test against the regex; return success/failure accordingly.
            return UsPhoneRegex.IsMatch(phoneNumber)
                ? ValidationResult.Success("Phone number is valid")
                : ValidationResult.Fail("Phone number format is invalid.");
        }
    }
}
