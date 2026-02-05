using OrderSystem.Refactored.Models;
using OrderSystem.Refactored.Services.Interfaces;

namespace OrderSystem.Refactored.Services;

/// <summary>
/// Tilauspalvelu - käsittelee tilauksia.
/// 
/// ✅ HYVÄ ESIMERKKI - DEPENDENCY INJECTION! ✅
/// 
/// Tämä luokka käyttää interfaceja ja ottaa riippuvuudet vastaan konstruktorissa.
/// Tämä tekee luokasta helpon testata, koska:
/// 1. Voit korvata riippuvuudet mock-objekteilla
/// 2. Testit eivät käytä oikeita palveluja
/// 3. Testit ovat nopeita, eristettyjä ja toistettavia
/// </summary>
public class OrderService
{
    // ✅ RATKAISU: Riippuvuudet ovat interfaceja!
    private readonly IPaymentService _paymentService;
    private readonly IInventoryService _inventoryService;
    private readonly INotificationService _notificationService;
    
    // Tilauslista (voisi olla myös IOrderRepository)
    private readonly List<Order> _orders = new();
    private int _nextOrderId = 1;
    
    /// <summary>
    /// Konstruktori - riippuvuudet injektoidaan ulkopuolelta.
    /// Tätä kutsutaan "Constructor Injection" tai "Dependency Injection".
    /// </summary>
    /// <param name="paymentService">Maksupalvelu</param>
    /// <param name="inventoryService">Varastopalvelu</param>
    /// <param name="notificationService">Ilmoituspalvelu</param>
    public OrderService(
        IPaymentService paymentService, 
        IInventoryService inventoryService,
        INotificationService notificationService)
    {
        // Varmistetaan että riippuvuudet eivät ole null
        _paymentService = paymentService ?? throw new ArgumentNullException(nameof(paymentService));
        _inventoryService = inventoryService ?? throw new ArgumentNullException(nameof(inventoryService));
        _notificationService = notificationService ?? throw new ArgumentNullException(nameof(notificationService));
    }
    
    /// <summary>
    /// Käsittelee tilauksen.
    /// </summary>
    /// <param name="order">Tilaus</param>
    /// <returns>true jos tilaus onnistui</returns>
    public bool ProcessOrder(Order order)
    {
        // Validoi tilaus
        if (order == null)
            throw new ArgumentNullException(nameof(order));
            
        if (order.Quantity <= 0)
            throw new ArgumentException("Quantity must be positive", nameof(order));
            
        if (order.TotalPrice <= 0)
            throw new ArgumentException("TotalPrice must be positive", nameof(order));
        
        // 1. Tarkista varasto
        // ✅ Kutsuu interfacea - voidaan mockata!
        if (!_inventoryService.CheckStock(order.ProductId, order.Quantity))
        {
            _notificationService.SendErrorNotification(order.CustomerId, "Out of stock");
            return false;
        }
        
        // 2. Veloita maksu
        // ✅ Kutsuu interfacea - voidaan mockata!
        if (!_paymentService.ProcessPayment(order.CustomerId, order.TotalPrice))
        {
            _notificationService.SendErrorNotification(order.CustomerId, "Payment failed");
            return false;
        }
        
        // 3. Vähennä varastosta
        _inventoryService.ReduceStock(order.ProductId, order.Quantity);
        
        // 4. Tallenna tilaus
        order.Id = _nextOrderId++;
        order.Status = "Completed";
        _orders.Add(order);
        
        // 5. Lähetä vahvistus
        _notificationService.SendOrderConfirmation(order.CustomerId, order.Id);
        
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
        
        // Lähetä peruutusvahvistus
        _notificationService.SendCancellationConfirmation(order.CustomerId, orderId);
        
        order.Status = "Cancelled";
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
    
    /// <summary>
    /// Hakee asiakkaan tilaukset.
    /// </summary>
    /// <param name="customerId">Asiakkaan tunniste</param>
    /// <returns>Lista tilauksista</returns>
    public List<Order> GetOrdersByCustomer(int customerId)
    {
        return _orders.Where(o => o.CustomerId == customerId).ToList();
    }
    
    /// <summary>
    /// Hakee kaikki tilaukset.
    /// </summary>
    /// <returns>Lista kaikista tilauksista</returns>
    public List<Order> GetAllOrders()
    {
        return _orders.ToList();
    }
}
