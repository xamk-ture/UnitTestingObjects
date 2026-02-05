namespace OrderSystem.Refactored.Services.Interfaces;

/// <summary>
/// Varastopalvelun rajapinta.
/// 
/// ✅ HYVÄ ESIMERKKI - Interface mahdollistaa mockaamisen!
/// </summary>
public interface IInventoryService
{
    /// <summary>
    /// Tarkistaa onko tuotetta varastossa riittävästi.
    /// </summary>
    /// <param name="productId">Tuotteen tunniste</param>
    /// <param name="quantity">Tarvittava määrä</param>
    /// <returns>true jos varastossa on tarpeeksi</returns>
    bool CheckStock(int productId, int quantity);
    
    /// <summary>
    /// Vähentää tuotetta varastosta.
    /// </summary>
    /// <param name="productId">Tuotteen tunniste</param>
    /// <param name="quantity">Vähennettävä määrä</param>
    void ReduceStock(int productId, int quantity);
    
    /// <summary>
    /// Lisää tuotetta varastoon.
    /// </summary>
    /// <param name="productId">Tuotteen tunniste</param>
    /// <param name="quantity">Lisättävä määrä</param>
    void AddStock(int productId, int quantity);
}
