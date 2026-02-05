using ShoppingCart.Models;

namespace ShoppingCart.Services;

/// <summary>
/// Ostoskoripalvelu - hallitsee ostoskoria.
/// 
/// ⚠️ HUONO ESIMERKKI - TIGHT COUPLING! ⚠️
/// 
/// Tämä luokka luo riippuvuutensa suoraan itse.
/// 
/// SINUN TEHTÄVÄSI:
/// 1. Luo interfacet: IProductService, IDiscountService, ILogger
/// 2. Muuta tämä luokka käyttämään interfaceja
/// 3. Lisää konstruktori, joka ottaa riippuvuudet vastaan
/// 4. Kirjoita testit ShoppingCart.Tests -projektissa
/// </summary>
public class ShoppingCartService
{
    // ❌ ONGELMA: Riippuvuudet luodaan suoraan luokan sisällä!
    private ProductService _productService = new ProductService();
    private DiscountService _discountService = new DiscountService();
    private LoggingService _loggingService = new LoggingService();
    
    // Ostoskorin sisältö
    private readonly List<CartItem> _items = new();
    
    /// <summary>
    /// Lisää tuotteen ostoskoriin.
    /// </summary>
    /// <param name="productId">Tuotteen tunniste</param>
    /// <param name="quantity">Lisättävä määrä</param>
    public void AddItem(int productId, int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be positive", nameof(quantity));
        
        // Hae tuote
        var product = _productService.GetProduct(productId);
        if (product == null)
            throw new ArgumentException("Product not found", nameof(productId));
        
        // Tarkista varasto
        if (product.StockQuantity < quantity)
            throw new InvalidOperationException($"Not enough stock. Available: {product.StockQuantity}");
        
        // Tarkista onko tuote jo korissa
        var existingItem = _items.FirstOrDefault(i => i.ProductId == productId);
        if (existingItem != null)
        {
            // Tarkista kokonaismäärä
            if (product.StockQuantity < existingItem.Quantity + quantity)
                throw new InvalidOperationException("Not enough stock for total quantity");
                
            existingItem.Quantity += quantity;
            _loggingService.Log($"Updated {product.Name}: now {existingItem.Quantity} in cart");
        }
        else
        {
            _items.Add(new CartItem
            {
                ProductId = productId,
                ProductName = product.Name,
                UnitPrice = product.Price,
                Quantity = quantity
            });
            _loggingService.Log($"Added {quantity}x {product.Name} to cart");
        }
    }
    
    /// <summary>
    /// Poistaa tuotteen ostoskorista.
    /// </summary>
    /// <param name="productId">Tuotteen tunniste</param>
    /// <returns>true jos tuote poistettiin, false jos ei löytynyt</returns>
    public bool RemoveItem(int productId)
    {
        var item = _items.FirstOrDefault(i => i.ProductId == productId);
        if (item == null)
            return false;
            
        _items.Remove(item);
        _loggingService.Log($"Removed {item.ProductName} from cart");
        return true;
    }
    
    /// <summary>
    /// Päivittää tuotteen määrän ostoskorissa.
    /// </summary>
    /// <param name="productId">Tuotteen tunniste</param>
    /// <param name="newQuantity">Uusi määrä</param>
    public void UpdateQuantity(int productId, int newQuantity)
    {
        if (newQuantity < 0)
            throw new ArgumentException("Quantity cannot be negative", nameof(newQuantity));
            
        if (newQuantity == 0)
        {
            RemoveItem(productId);
            return;
        }
        
        var item = _items.FirstOrDefault(i => i.ProductId == productId);
        if (item == null)
            throw new InvalidOperationException("Item not in cart");
        
        // Tarkista varasto
        var product = _productService.GetProduct(productId);
        if (product != null && product.StockQuantity < newQuantity)
            throw new InvalidOperationException("Not enough stock");
            
        item.Quantity = newQuantity;
        _loggingService.Log($"Updated {item.ProductName} quantity to {newQuantity}");
    }
    
    /// <summary>
    /// Tyhjentää ostoskorin.
    /// </summary>
    public void ClearCart()
    {
        _items.Clear();
        _loggingService.Log("Cart cleared");
    }
    
    /// <summary>
    /// Laskee ostoskorin kokonaishinnan.
    /// </summary>
    /// <param name="discountCode">Valinnainen alennuskoodi</param>
    /// <returns>Kokonaishinta alennuksen jälkeen</returns>
    public decimal CalculateTotal(string? discountCode = null)
    {
        if (!_items.Any())
            return 0;
            
        decimal subtotal = _items.Sum(i => i.TotalPrice);
        
        if (!string.IsNullOrEmpty(discountCode))
        {
            var discount = _discountService.GetDiscount(discountCode);
            if (discount != null && discount.IsValid)
            {
                // Tarkista minimisumma
                if (subtotal >= discount.MinimumOrderAmount)
                {
                    decimal discountAmount = subtotal * (discount.Percentage / 100m);
                    subtotal -= discountAmount;
                    _loggingService.Log($"Applied discount {discountCode}: -{discountAmount:C}");
                }
                else
                {
                    _loggingService.Log($"Discount {discountCode} requires minimum order of {discount.MinimumOrderAmount:C}");
                }
            }
            else
            {
                _loggingService.Log($"Invalid or expired discount code: {discountCode}");
            }
        }
        
        return subtotal;
    }
    
    /// <summary>
    /// Palauttaa ostoskorin sisällön.
    /// </summary>
    public List<CartItem> GetItems() => _items.ToList();
    
    /// <summary>
    /// Palauttaa tuotteiden lukumäärän ostoskorissa.
    /// </summary>
    public int GetItemCount() => _items.Sum(i => i.Quantity);
    
    /// <summary>
    /// Tarkistaa onko ostoskori tyhjä.
    /// </summary>
    public bool IsEmpty() => !_items.Any();
}
