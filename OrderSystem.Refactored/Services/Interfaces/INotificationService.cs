namespace OrderSystem.Refactored.Services.Interfaces;

/// <summary>
/// Ilmoituspalvelun rajapinta.
/// 
/// ✅ HYVÄ ESIMERKKI - Interface mahdollistaa mockaamisen!
/// 
/// Ilman interfacea testit lähettäisivät oikeita sähköposteja!
/// </summary>
public interface INotificationService
{
    /// <summary>
    /// Lähettää tilausvahvistuksen asiakkaalle.
    /// </summary>
    /// <param name="customerId">Asiakkaan tunniste</param>
    /// <param name="orderId">Tilauksen tunniste</param>
    void SendOrderConfirmation(int customerId, int orderId);
    
    /// <summary>
    /// Lähettää peruutusvahvistuksen asiakkaalle.
    /// </summary>
    /// <param name="customerId">Asiakkaan tunniste</param>
    /// <param name="orderId">Tilauksen tunniste</param>
    void SendCancellationConfirmation(int customerId, int orderId);
    
    /// <summary>
    /// Lähettää virheilmoituksen.
    /// </summary>
    /// <param name="customerId">Asiakkaan tunniste</param>
    /// <param name="message">Virheilmoitus</param>
    void SendErrorNotification(int customerId, string message);
}
