namespace OrderSystem.Services;

/// <summary>
/// Varastopalvelu - hallitsee tuotevarastoa.
/// HUOM: Tämä on konkreettinen luokka ilman interfacea!
/// </summary>
public class InventoryService
{
    // Simuloidaan varastotietokantaa
    private readonly Dictionary<int, int> _stock = new()
    {
        { 1, 100 },  // Tuote 1: 100 kpl
        { 2, 50 },   // Tuote 2: 50 kpl
        { 3, 0 },    // Tuote 3: Loppu!
        { 4, 10 }    // Tuote 4: 10 kpl
    };
    
    /// <summary>
    /// Tarkistaa onko tuotetta varastossa riittävästi.
    /// </summary>
    /// <param name="productId">Tuotteen tunniste</param>
    /// <param name="quantity">Tarvittava määrä</param>
    /// <returns>true jos varastossa on tarpeeksi</returns>
    public bool CheckStock(int productId, int quantity)
    {
        // Simuloidaan tietokantakutsu (oikea olisi hidas)
        Thread.Sleep(50);
        
        if (!_stock.ContainsKey(productId))
        {
            Console.WriteLine($"[InventoryService] Tuotetta {productId} ei löydy!");
            return false;
        }
        
        bool hasStock = _stock[productId] >= quantity;
        Console.WriteLine($"[InventoryService] Tuote {productId}: {_stock[productId]} kpl varastossa, " +
                          $"tarvitaan {quantity} -> {(hasStock ? "OK" : "EI RIITÄ")}");
        return hasStock;
    }
    
    /// <summary>
    /// Vähentää tuotetta varastosta.
    /// </summary>
    /// <param name="productId">Tuotteen tunniste</param>
    /// <param name="quantity">Vähennettävä määrä</param>
    public void ReduceStock(int productId, int quantity)
    {
        // Simuloidaan tietokantakutsu
        Thread.Sleep(50);
        
        if (_stock.ContainsKey(productId))
        {
            _stock[productId] -= quantity;
            Console.WriteLine($"[InventoryService] Vähennetty {quantity} kpl tuotetta {productId}. " +
                              $"Jäljellä: {_stock[productId]} kpl");
        }
    }
    
    /// <summary>
    /// Lisää tuotetta varastoon.
    /// </summary>
    /// <param name="productId">Tuotteen tunniste</param>
    /// <param name="quantity">Lisättävä määrä</param>
    public void AddStock(int productId, int quantity)
    {
        // Simuloidaan tietokantakutsu
        Thread.Sleep(50);
        
        if (_stock.ContainsKey(productId))
        {
            _stock[productId] += quantity;
        }
        else
        {
            _stock[productId] = quantity;
        }
        
        Console.WriteLine($"[InventoryService] Lisätty {quantity} kpl tuotetta {productId}. " +
                          $"Nyt varastossa: {_stock[productId]} kpl");
    }
}
