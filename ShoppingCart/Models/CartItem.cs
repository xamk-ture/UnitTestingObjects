namespace ShoppingCart.Models;

/// <summary>
/// Ostoskorin tuote.
/// </summary>
public class CartItem
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    
    /// <summary>
    /// Laskee tuotteen kokonaishinnan.
    /// </summary>
    public decimal TotalPrice => UnitPrice * Quantity;
}
