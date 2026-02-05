namespace OrderSystem.Refactored.Services.Interfaces;

/// <summary>
/// Maksupalvelun rajapinta.
/// 
/// ✅ HYVÄ ESIMERKKI - Interface mahdollistaa mockaamisen!
/// 
/// Interfacen käyttäminen tarkoittaa, että voit luoda mock-objektin
/// testeissä ilman että tarvitset oikeaa maksupalvelua.
/// </summary>
public interface IPaymentService
{
    /// <summary>
    /// Veloittaa maksun asiakkaalta.
    /// </summary>
    /// <param name="customerId">Asiakkaan tunniste</param>
    /// <param name="amount">Veloitettava summa</param>
    /// <returns>true jos maksu onnistui, false jos ei</returns>
    bool ProcessPayment(int customerId, decimal amount);
    
    /// <summary>
    /// Palauttaa maksun asiakkaalle.
    /// </summary>
    /// <param name="customerId">Asiakkaan tunniste</param>
    /// <param name="amount">Palautettava summa</param>
    /// <returns>true jos palautus onnistui</returns>
    bool RefundPayment(int customerId, decimal amount);
}
