using JsonEvaluator.Models;

namespace JsonEvaluator.Services;

/// <summary>
/// Validates input data before processing.
/// </summary>
public class Validator
{
    /// <summary>
    /// Validates the input model against business rules.
    /// Returns a list of error messages (empty if valid).
    /// </summary>
    /// <param name="input">The input order to validate.</param>
    /// <returns>List of validation errors.</returns>
    public List<string> Validate(InputModel input)
    {
        // Create a list to collect all validation errors
        var errors = new List<string>();

        // Rule 1: Customer must not be empty
        if (string.IsNullOrWhiteSpace(input.Customer))
        {
            errors.Add("Customer name is required");
        }

        // Rule 2: Items must have at least 1 item
        if (input.Items == null || input.Items.Count == 0)
        {
            errors.Add("Order must have at least one item");
        }

        // Rule 3: Discount cannot exceed 20%
        if (input.Discount > 20)
        {
            errors.Add("Discount cannot exceed 20%");
        }

        return errors;
    }
}
