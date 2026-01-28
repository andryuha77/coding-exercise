namespace JsonEvaluator.Models;

/// <summary>
/// Maps the input JSON structure for an order.
/// </summary>
public class InputModel
{
    /// <summary>
    /// Unique identifier for the order.
    /// </summary>
    public string OrderId { get; set; } = string.Empty;

    /// <summary>
    /// Customer name.
    /// </summary>
    public string Customer { get; set; } = string.Empty;

    /// <summary>
    /// List of items in the order.
    /// </summary>
    public List<OrderItem> Items { get; set; } = new List<OrderItem>();

    /// <summary>
    /// Discount percentage (0-100).
    /// </summary>
    public decimal Discount { get; set; }

    /// <summary>
    /// Shipping method: "express" or "standard".
    /// </summary>
    public string ShippingMethod { get; set; } = string.Empty;
}

/// <summary>
/// Represents a single item in an order.
/// </summary>
public class OrderItem
{
    /// <summary>
    /// Product name.
    /// </summary>
    public string Product { get; set; } = string.Empty;

    /// <summary>
    /// Quantity ordered.
    /// </summary>
    public int Quantity { get; set; }

    /// <summary>
    /// Price per unit.
    /// </summary>
    public decimal Price { get; set; }
}
