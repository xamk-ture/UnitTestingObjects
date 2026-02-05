namespace OrderSystem.Refactored.Models;

/// <summary>
/// Tilausmalli - sisältää tilauksen tiedot.
/// </summary>
public class Order
{
    /// <summary>
    /// Tilauksen yksilöivä tunniste.
    /// </summary>
    public int Id { get; set; }
    
    /// <summary>
    /// Asiakkaan tunniste.
    /// </summary>
    public int CustomerId { get; set; }
    
    /// <summary>
    /// Tuotteen tunniste.
    /// </summary>
    public int ProductId { get; set; }
    
    /// <summary>
    /// Tilattava määrä.
    /// </summary>
    public int Quantity { get; set; }
    
    /// <summary>
    /// Tilauksen kokonaishinta.
    /// </summary>
    public decimal TotalPrice { get; set; }
    
    /// <summary>
    /// Tilauksen luontiaika.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    /// <summary>
    /// Tilauksen tila (esim. "Pending", "Completed", "Cancelled").
    /// </summary>
    public string Status { get; set; } = "Pending";
}
