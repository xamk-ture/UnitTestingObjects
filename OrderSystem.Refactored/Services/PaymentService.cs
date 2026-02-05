using OrderSystem.Refactored.Services.Interfaces;

namespace OrderSystem.Refactored.Services;

/// <summary>
/// Maksupalvelun konkreettinen toteutus.
/// Toteuttaa IPaymentService-interfacen.
/// </summary>
public class PaymentService : IPaymentService
{
    private readonly Dictionary<int, decimal> _customerBalances = new()
    {
        { 1, 1000.00m },
        { 2, 500.00m },
        { 3, 100.00m }
    };
    
    public bool ProcessPayment(int customerId, decimal amount)
    {
        Thread.Sleep(100); // Simuloidaan viive
        
        if (!_customerBalances.ContainsKey(customerId))
            return false;
            
        if (_customerBalances[customerId] < amount)
            return false;
            
        _customerBalances[customerId] -= amount;
        Console.WriteLine($"[PaymentService] Veloitettu {amount:C} asiakkaalta {customerId}");
        return true;
    }
    
    public bool RefundPayment(int customerId, decimal amount)
    {
        Thread.Sleep(100); // Simuloidaan viive
        
        if (!_customerBalances.ContainsKey(customerId))
            return false;
            
        _customerBalances[customerId] += amount;
        Console.WriteLine($"[PaymentService] Palautettu {amount:C} asiakkaalle {customerId}");
        return true;
    }
}
