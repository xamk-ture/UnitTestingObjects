namespace ShoppingCart.Services;

/// <summary>
/// Lokituspalvelu.
/// 
/// ⚠️ HUOM: Tämä on konkreettinen luokka ilman interfacea!
/// Sinun tehtäväsi on luoda ILogger-interface.
/// </summary>
public class LoggingService
{
    private readonly List<string> _logs = new();
    
    /// <summary>
    /// Kirjaa viestin lokiin.
    /// </summary>
    public void Log(string message)
    {
        var logEntry = $"[{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}] INFO: {message}";
        _logs.Add(logEntry);
        Console.WriteLine(logEntry);
    }
    
    /// <summary>
    /// Kirjaa virheen lokiin.
    /// </summary>
    public void LogError(string message, Exception? ex = null)
    {
        var logEntry = $"[{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}] ERROR: {message}";
        if (ex != null)
        {
            logEntry += $" | Exception: {ex.Message}";
        }
        _logs.Add(logEntry);
        Console.WriteLine(logEntry);
    }
    
    /// <summary>
    /// Palauttaa kaikki lokimerkinnät.
    /// </summary>
    public List<string> GetLogs() => _logs.ToList();
}
