# Logic App + .NET Validation

## Objective
HTTP-triggered Logic App calls custom .NET validation for email & phone, returns structured results.

## Projects
- ValidatorLib (Class Library)
- ValidationFunctionApp (Azure Functions - HTTP trigger)

## Build
dotnet build ValidatorLib -c Release
cd ValidationFunctionApp
dotnet add reference ../ValidatorLib/ValidatorLib.csproj
func start

## Logic App
- Trigger: HTTP
- Parse JSON
- Action: Azure Function (ValidateCustomer)
- Condition: emailValidation.isValid && phoneValidation.isValid
- Response: 200/400 with function body

## Sample Input
{ "customerId": "12345", "email": "john.doe@example.com", "phoneNumber": "123-456-7890" }

## Sample Output (Success)
{
  "customerId": "12345",
  "emailValidation": { "isValid": true, "message": "Email is valid" },
  "phoneValidation": { "isValid": true, "message": "Phone number is valid" },
  "status": "Success"
}

## Assumptions
- US-style phone validation.
- Azure Function is used by Logic App via "Azure Functions" action.
