using ShoppingCart.Models;

namespace ShoppingCart.Services;

/// <summary>
/// Alennuspalvelu - hallitsee alennuskoodeja.
/// 
/// ⚠️ HUOM: Tämä on konkreettinen luokka ilman interfacea!
/// Sinun tehtäväsi on luoda IDiscountService-interface.
/// </summary>
public class DiscountService
{
    private readonly Dictionary<string, Discount> _discounts = new()
    {
        { "SUMMER10", new Discount { Code = "SUMMER10", Percentage = 10, ExpiryDate = DateTime.UtcNow.AddMonths(1), MinimumOrderAmount = 50 } },
        { "VIP20", new Discount { Code = "VIP20", Percentage = 20, ExpiryDate = DateTime.UtcNow.AddMonths(3), MinimumOrderAmount = 100 } },
        { "EXPIRED", new Discount { Code = "EXPIRED", Percentage = 50, ExpiryDate = DateTime.UtcNow.AddDays(-1), MinimumOrderAmount = 0 } } // Vanhentunut!
    };
    
    /// <summary>
    /// Hakee alennuskoodin tiedot.
    /// </summary>
    public Discount? GetDiscount(string code)
    {
        Thread.Sleep(50); // Simuloidaan tietokantakutsu
        
        if (string.IsNullOrWhiteSpace(code))
            return null;
            
        if (_discounts.TryGetValue(code.ToUpper(), out var discount))
        {
            Console.WriteLine($"[DiscountService] Alennuskoodi {code}: {discount.Percentage}%");
            return discount;
        }
        
        Console.WriteLine($"[DiscountService] Alennuskoodia {code} ei löydy!");
        return null;
    }
    
    /// <summary>
    /// Tarkistaa onko alennuskoodi voimassa.
    /// </summary>
    public bool IsValidCode(string code)
    {
        var discount = GetDiscount(code);
        return discount != null && discount.IsValid;
    }
}
