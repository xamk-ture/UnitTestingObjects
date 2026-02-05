namespace OrderSystem.Services;

/// <summary>
/// Maksupalvelu - käsittelee maksutapahtumia.
/// HUOM: Tämä on konkreettinen luokka ilman interfacea!
/// </summary>
public class PaymentService
{
    // Simuloidaan maksutietokantaa
    private readonly Dictionary<int, decimal> _customerBalances = new()
    {
        { 1, 1000.00m },
        { 2, 500.00m },
        { 3, 100.00m }
    };
    
    /// <summary>
    /// Veloittaa maksun asiakkaalta.
    /// </summary>
    /// <param name="customerId">Asiakkaan tunniste</param>
    /// <param name="amount">Veloitettava summa</param>
    /// <returns>true jos maksu onnistui, false jos ei</returns>
    public bool ProcessPayment(int customerId, decimal amount)
    {
        // Simuloidaan viive (oikea maksupalvelu olisi hidas)
        Thread.Sleep(200);
        
        if (!_customerBalances.ContainsKey(customerId))
            return false;
            
        if (_customerBalances[customerId] < amount)
            return false;
            
        _customerBalances[customerId] -= amount;
        Console.WriteLine($"[PaymentService] Veloitettu {amount:C} asiakkaalta {customerId}");
        return true;
    }
    
    /// <summary>
    /// Palauttaa maksun asiakkaalle.
    /// </summary>
    /// <param name="customerId">Asiakkaan tunniste</param>
    /// <param name="amount">Palautettava summa</param>
    /// <returns>true jos palautus onnistui</returns>
    public bool RefundPayment(int customerId, decimal amount)
    {
        // Simuloidaan viive
        Thread.Sleep(200);
        
        if (!_customerBalances.ContainsKey(customerId))
            return false;
            
        _customerBalances[customerId] += amount;
        Console.WriteLine($"[PaymentService] Palautettu {amount:C} asiakkaalle {customerId}");
        return true;
    }
}
