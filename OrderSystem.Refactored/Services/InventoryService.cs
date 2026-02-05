using OrderSystem.Refactored.Services.Interfaces;

namespace OrderSystem.Refactored.Services;

/// <summary>
/// Varastopalvelun konkreettinen toteutus.
/// Toteuttaa IInventoryService-interfacen.
/// </summary>
public class InventoryService : IInventoryService
{
    private readonly Dictionary<int, int> _stock = new()
    {
        { 1, 100 },
        { 2, 50 },
        { 3, 0 },
        { 4, 10 }
    };
    
    public bool CheckStock(int productId, int quantity)
    {
        Thread.Sleep(50); // Simuloidaan viive
        
        if (!_stock.ContainsKey(productId))
        {
            Console.WriteLine($"[InventoryService] Tuotetta {productId} ei löydy!");
            return false;
        }
        
        bool hasStock = _stock[productId] >= quantity;
        Console.WriteLine($"[InventoryService] Tuote {productId}: {_stock[productId]} kpl, " +
                          $"tarvitaan {quantity} -> {(hasStock ? "OK" : "EI RIITÄ")}");
        return hasStock;
    }
    
    public void ReduceStock(int productId, int quantity)
    {
        Thread.Sleep(50);
        
        if (_stock.ContainsKey(productId))
        {
            _stock[productId] -= quantity;
            Console.WriteLine($"[InventoryService] Vähennetty {quantity} kpl tuotetta {productId}");
        }
    }
    
    public void AddStock(int productId, int quantity)
    {
        Thread.Sleep(50);
        
        if (_stock.ContainsKey(productId))
        {
            _stock[productId] += quantity;
        }
        else
        {
            _stock[productId] = quantity;
        }
        
        Console.WriteLine($"[InventoryService] Lisätty {quantity} kpl tuotetta {productId}");
    }
}
