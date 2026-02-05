using OrderSystem.Models;

namespace OrderSystem.Services;

/// <summary>
/// Tilauspalvelu - käsittelee tilauksia.
/// 
/// ⚠️ HUONO ESIMERKKI - TIGHT COUPLING! ⚠️
/// 
/// Tämä luokka luo riippuvuutensa suoraan itse (new PaymentService(), new InventoryService()).
/// Tämä tekee luokasta vaikean testata, koska:
/// 1. Et voi korvata riippuvuuksia mock-objekteilla
/// 2. Testit käyttävät oikeita palveluja (hitaita, ulkoisia)
/// 3. Testit eivät ole eristettyjä tai toistettavia
/// 
/// Katso OrderSystem.Refactored -projekti paremmasta toteutuksesta!
/// </summary>
public class OrderService
{
    // ❌ ONGELMA: Riippuvuudet luodaan suoraan luokan sisällä!
    // Tämä on "tight coupling" - tiukka kytkentä
    private PaymentService _paymentService = new PaymentService();
    private InventoryService _inventoryService = new InventoryService();
    
    // Simuloidaan tilauslistaa
    private List<Order> _orders = new List<Order>();
    private int _nextOrderId = 1;
    
    /// <summary>
    /// Käsittelee tilauksen.
    /// </summary>
    /// <param name="order">Tilaus</param>
    /// <returns>true jos tilaus onnistui</returns>
    public bool ProcessOrder(Order order)
    {
        // Validoi tilaus
        if (order.Quantity <= 0)
            throw new ArgumentException("Quantity must be positive", nameof(order));
            
        if (order.TotalPrice <= 0)
            throw new ArgumentException("TotalPrice must be positive", nameof(order));
        
        // 1. Tarkista varasto
        // ❌ ONGELMA: Kutsuu oikeaa InventoryService:ä!
        if (!_inventoryService.CheckStock(order.ProductId, order.Quantity))
        {
            Console.WriteLine("[OrderService] Tilaus epäonnistui: Tuotetta ei ole varastossa");
            return false;
        }
        
        // 2. Veloita maksu
        // ❌ ONGELMA: Kutsuu oikeaa PaymentService:ä!
        if (!_paymentService.ProcessPayment(order.CustomerId, order.TotalPrice))
        {
            Console.WriteLine("[OrderService] Tilaus epäonnistui: Maksu epäonnistui");
            return false;
        }
        
        // 3. Vähennä varastosta
        _inventoryService.ReduceStock(order.ProductId, order.Quantity);
        
        // 4. Tallenna tilaus
        order.Id = _nextOrderId++;
        order.Status = "Completed";
        _orders.Add(order);
        
        Console.WriteLine($"[OrderService] Tilaus #{order.Id} käsitelty onnistuneesti!");
        return true;
    }
    
    /// <summary>
    /// Peruuttaa tilauksen.
    /// </summary>
    /// <param name="orderId">Tilauksen tunniste</param>
    /// <returns>true jos peruutus onnistui</returns>
    public bool CancelOrder(int orderId)
    {
        var order = _orders.FirstOrDefault(o => o.Id == orderId);
        if (order == null)
            return false;
            
        if (order.Status == "Cancelled")
            return false;
        
        // Palauta maksu
        _paymentService.RefundPayment(order.CustomerId, order.TotalPrice);
        
        // Palauta varasto
        _inventoryService.AddStock(order.ProductId, order.Quantity);
        
        order.Status = "Cancelled";
        Console.WriteLine($"[OrderService] Tilaus #{orderId} peruutettu");
        return true;
    }
    
    /// <summary>
    /// Hakee tilauksen.
    /// </summary>
    /// <param name="orderId">Tilauksen tunniste</param>
    /// <returns>Tilaus tai null</returns>
    public Order? GetOrder(int orderId)
    {
        return _orders.FirstOrDefault(o => o.Id == orderId);
    }
    
    /// <summary>
    /// Laskee tilauksen kokonaishinnan alennuksella.
    /// </summary>
    /// <param name="unitPrice">Yksikköhinta</param>
    /// <param name="quantity">Määrä</param>
    /// <param name="discountPercent">Alennusprosentti (0-100)</param>
    /// <returns>Kokonaishinta</returns>
    public decimal CalculateOrderTotal(decimal unitPrice, int quantity, decimal discountPercent = 0)
    {
        if (unitPrice < 0)
            throw new ArgumentException("UnitPrice cannot be negative", nameof(unitPrice));
        if (quantity < 0)
            throw new ArgumentException("Quantity cannot be negative", nameof(quantity));
        if (discountPercent < 0 || discountPercent > 100)
            throw new ArgumentException("DiscountPercent must be between 0 and 100", nameof(discountPercent));
            
        decimal subtotal = unitPrice * quantity;
        decimal discount = subtotal * (discountPercent / 100m);
        return subtotal - discount;
    }
}
