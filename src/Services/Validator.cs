using JsonEvaluator.Models;

namespace JsonEvaluator.Services;

/// <summary>
/// Validates input data before processing.
/// </summary>
public class Validator
{
    /// <summary>
    /// Validates the input model.
    /// </summary>
    /// <param name="input">The input to validate.</param>
    /// <returns>True if valid, false otherwise.</returns>
    public bool Validate(InputModel input)
    {
        // TODO: Add validation logic
        // Example:
        // if (input == null) return false;
        // if (string.IsNullOrEmpty(input.Id)) return false;
        
        return true;
    }
}
