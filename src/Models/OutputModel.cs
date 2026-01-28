namespace JsonEvaluator.Models;

/// <summary>
/// Maps the output JSON structure for an evaluated order.
/// </summary>
public class OutputModel
{
    /// <summary>
    /// Unique identifier for the order.
    /// </summary>
    public string OrderId { get; set; } = string.Empty;

    /// <summary>
    /// Whether the order passed all validation rules.
    /// </summary>
    public bool IsValid { get; set; }

    /// <summary>
    /// List of validation error messages (empty if valid).
    /// </summary>
    public List<string> Errors { get; set; } = new List<string>();

    /// <summary>
    /// Sum of (quantity × price) for all items.
    /// </summary>
    public decimal Subtotal { get; set; }

    /// <summary>
    /// Discount amount applied (subtotal × discount percentage).
    /// </summary>
    public decimal DiscountAmount { get; set; }

    /// <summary>
    /// Shipping cost based on shipping method.
    /// </summary>
    public decimal ShippingCost { get; set; }

    /// <summary>
    /// Final total (subtotal - discountAmount + shippingCost).
    /// </summary>
    public decimal Total { get; set; }
}
