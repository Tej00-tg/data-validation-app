// File: ValidatorLib/ValidationResult.cs
namespace ValidatorLib   // Declare a namespace to group our library classes logically.
{
    // A simple DTO to carry validation outcomes.
    public class ValidationResult
    {
        // True if the input passes validation.
        public bool IsValid { get; set; }

        // Human-readable explanation of the result (success or why it failed).
        public string Message { get; set; } = string.Empty;

        // Convenience factory for a success result.
        public static ValidationResult Success(string message = "Valid") => new ValidationResult
        {
            IsValid = true,     // Mark as valid.
            Message = message   // Default success message, can be overridden.
        };

        // Convenience factory for a failure result.
        public static ValidationResult Fail(string message) => new ValidationResult
        {
            IsValid = false,    // Mark as invalid.
            Message = message   // Provide the reason.
        };
    }
}
