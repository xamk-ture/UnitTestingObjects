using OrderSystem.Refactored.Services.Interfaces;

namespace OrderSystem.Refactored.Services;

/// <summary>
/// Ilmoituspalvelun konkreettinen toteutus.
/// Toteuttaa INotificationService-interfacen.
/// </summary>
public class NotificationService : INotificationService
{
    public void SendOrderConfirmation(int customerId, int orderId)
    {
        Thread.Sleep(200); // Simuloidaan sähköpostin lähetys
        Console.WriteLine($"[NotificationService] Tilausvahvistus lähetetty asiakkaalle {customerId} " +
                          $"(tilaus #{orderId})");
    }
    
    public void SendCancellationConfirmation(int customerId, int orderId)
    {
        Thread.Sleep(200);
        Console.WriteLine($"[NotificationService] Peruutusvahvistus lähetetty asiakkaalle {customerId} " +
                          $"(tilaus #{orderId})");
    }
    
    public void SendErrorNotification(int customerId, string message)
    {
        Thread.Sleep(200);
        Console.WriteLine($"[NotificationService] Virheilmoitus lähetetty asiakkaalle {customerId}: {message}");
    }
}
