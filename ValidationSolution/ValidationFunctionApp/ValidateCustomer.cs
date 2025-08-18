// File: ValidationFunctionApp/ValidateCustomer.cs
using System.IO;                              // For reading request body stream.
using System.Threading.Tasks;                 // For async/await Task signatures.
using Microsoft.AspNetCore.Mvc;              // For IActionResult + ActionResult types.
using Microsoft.Azure.WebJobs;                // For FunctionName attribute in in-process model.
using Microsoft.Azure.WebJobs.Extensions.Http;// For HttpTrigger attribute.
using Microsoft.AspNetCore.Http;              // For HttpRequest (incoming HTTP).
using System.Text.Json;                       // For JSON serialization/deserialization.
using System.Text.Json.Serialization;         // For JsonPropertyName attributes.
using ValidatorLib;                           // Use our custom validator library.

namespace ValidationFunctionApp               // App namespace.
{
    public class ValidateCustomer             // A container class for our function.
    {
        // DTO that mirrors the incoming JSON payload.
        private class CustomerInput
        {
            [JsonPropertyName("customerId")]   // Map JSON "customerId" to this property.
            public string? CustomerId { get; set; }

            [JsonPropertyName("email")]        // Map JSON "email" to this property.
            public string? Email { get; set; }

            [JsonPropertyName("phoneNumber")]  // Map JSON "phoneNumber" to this property.
            public string? PhoneNumber { get; set; }
        }

        // DTO for the combined output (matches assignment's sample output).
        private class CustomerValidationResponse
        {
            [JsonPropertyName("customerId")]
            public string? CustomerId { get; set; }

            [JsonPropertyName("emailValidation")]
            public ValidationResult EmailValidation { get; set; } = new ValidationResult();

            [JsonPropertyName("phoneValidation")]
            public ValidationResult PhoneValidation { get; set; } = new ValidationResult();

            [JsonPropertyName("status")]
            public string Status { get; set; } = "Unknown";
        }

        [FunctionName("ValidateCustomer")] // Names the Function for discovery/invocation.
        public async Task<IActionResult> Run(
            // Bind to HTTP Trigger; supports both GET and POST, but we’ll parse JSON (POST expected).
            [HttpTrigger(AuthorizationLevel.Function, "post", "get", Route = null)]
            HttpRequest req)
        {
            // Read the request body into a string (for POST with JSON).
            string body = await new StreamReader(req.Body).ReadToEndAsync();

            // Attempt to deserialize; if GET with query string, fallback later.
            CustomerInput? input = null;

            // Try to parse JSON if present.
            if (!string.IsNullOrWhiteSpace(body))
            {
                // Use System.Text.Json for speed and low allocations.
                input = JsonSerializer.Deserialize<CustomerInput>(body);
            }

            // If body was empty or malformed, try to pick up values from query string.
            input ??= new CustomerInput
            {
                CustomerId  = req.Query["customerId"],
                Email       = req.Query["email"],
                PhoneNumber = req.Query["phoneNumber"]
            };

            // If still no email/phone, return a 400 Bad Request with guidance.
            if (string.IsNullOrWhiteSpace(input.Email) || string.IsNullOrWhiteSpace(input.PhoneNumber))
            {
                return new BadRequestObjectResult(new
                {
                    error = "Missing required 'email' or 'phoneNumber'.",
                    example = new {
                        customerId = "12345",
                        email = "john.doe@example.com",
                        phoneNumber = "123-456-7890"
                    }
                });
            }

            // Run validations via our shared library.
            var emailResult = CustomerValidator.ValidateEmail(input.Email);
            var phoneResult = CustomerValidator.ValidatePhoneNumber(input.PhoneNumber);

            // Build the response payload.
            var response = new CustomerValidationResponse
            {
                CustomerId       = input.CustomerId,
                EmailValidation  = emailResult,
                PhoneValidation  = phoneResult,
                Status           = (emailResult.IsValid && phoneResult.IsValid) ? "Success" : "Error"
            };

            // Return 200 OK with JSON body (Logic App will consume this).
            return new OkObjectResult(response);
        }
    }
}
