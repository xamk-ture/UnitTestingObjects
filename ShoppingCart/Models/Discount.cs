namespace ShoppingCart.Models;

/// <summary>
/// Alennuskoodimalli.
/// </summary>
public class Discount
{
    public string Code { get; set; } = string.Empty;
    public decimal Percentage { get; set; }
    public DateTime ExpiryDate { get; set; }
    public decimal MinimumOrderAmount { get; set; }
    
    /// <summary>
    /// Tarkistaa onko alennuskoodi voimassa.
    /// </summary>
    public bool IsValid => DateTime.UtcNow < ExpiryDate;
}
