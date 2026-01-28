using JsonEvaluator.Models;

namespace JsonEvaluator.Services;

/// <summary>
/// Applies evaluation rules and produces output.
/// </summary>
public class Evaluator
{
    /// <summary>
    /// Evaluates a valid order and calculates totals.
    /// </summary>
    /// <param name="input">The validated input order.</param>
    /// <returns>The evaluated output with calculated values.</returns>
    public OutputModel Evaluate(InputModel input)
    {
        var output = new OutputModel
        {
            OrderId = input.OrderId,
            IsValid = true,
            Errors = new List<string>()
        };

        // Rule 1: Subtotal = sum of (quantity × price) for all items
        decimal subtotal = 0;
        foreach (var item in input.Items)
        {
            subtotal += item.Quantity * item.Price;
        }
        output.Subtotal = Math.Round(subtotal, 2);

        // Rule 2: DiscountAmount = subtotal × (discount / 100)
        output.DiscountAmount = Math.Round(subtotal * (input.Discount / 100), 2);

        // Rule 3: ShippingCost based on shipping method
        if (input.ShippingMethod.ToLower() == "express")
        {
            output.ShippingCost = 15.00m;
        }
        else // "standard" or default
        {
            output.ShippingCost = 5.00m;
        }

        // Rule 4: Total = subtotal - discountAmount + shippingCost
        output.Total = Math.Round(output.Subtotal - output.DiscountAmount + output.ShippingCost, 2);

        return output;
    }

    /// <summary>
    /// Creates an invalid output result with errors.
    /// </summary>
    /// <param name="orderId">The order ID.</param>
    /// <param name="errors">List of validation errors.</param>
    /// <returns>Output with IsValid=false and zero values.</returns>
    public OutputModel CreateInvalidResult(string orderId, List<string> errors)
    {
        return new OutputModel
        {
            OrderId = orderId,
            IsValid = false,
            Errors = errors,
            Subtotal = 0,
            DiscountAmount = 0,
            ShippingCost = 0,
            Total = 0
        };
    }
}
