using Moq;
using OrderSystem.Refactored.Models;
using OrderSystem.Refactored.Services;
using OrderSystem.Refactored.Services.Interfaces;
using Xunit;

namespace OrderSystem.Refactored.Tests;

/// <summary>
/// OrderService-luokan testit.
/// 
/// Tämä tiedosto sisältää:
/// - Valmiita esimerkkitestejä (opi näistä!)
/// - TODO-kommentteja testeille, jotka sinun pitää kirjoittaa
/// 
/// Tavoite: Kirjoita vähintään 8 testiä!
/// </summary>
public class OrderServiceTests
{
    // Yhteiset mock-objektit
    private readonly Mock<IPaymentService> _paymentMock;
    private readonly Mock<IInventoryService> _inventoryMock;
    private readonly Mock<INotificationService> _notificationMock;
    private readonly OrderService _orderService;
    
    /// <summary>
    /// Konstruktori - ajetaan ennen jokaista testiä.
    /// Luo uudet mock-objektit ja OrderService-instanssin.
    /// </summary>
    public OrderServiceTests()
    {
        _paymentMock = new Mock<IPaymentService>();
        _inventoryMock = new Mock<IInventoryService>();
        _notificationMock = new Mock<INotificationService>();
        
        _orderService = new OrderService(
            _paymentMock.Object,
            _inventoryMock.Object,
            _notificationMock.Object);
    }
    
    /// <summary>
    /// Apumetodi: Luo testitilauksen.
    /// </summary>
    private Order CreateTestOrder(
        int id = 0, 
        int customerId = 123, 
        int productId = 456, 
        int quantity = 2, 
        decimal totalPrice = 100m)
    {
        return new Order
        {
            Id = id,
            CustomerId = customerId,
            ProductId = productId,
            Quantity = quantity,
            TotalPrice = totalPrice
        };
    }

    #region VALMIIT ESIMERKKITESTIT - Opi näistä!

    /// <summary>
    /// Esimerkki 1: Happy path - kaikki menee hyvin.
    /// 
    /// Tämä testi näyttää miten:
    /// 1. Luodaan mockit ja konfiguroidaan ne (Setup + Returns)
    /// 2. Kutsutaan testattavaa metodia
    /// 3. Tarkistetaan tulos (Assert)
    /// 4. Varmistetaan että oikeat metodit kutsuttiin (Verify)
    /// </summary>
    [Fact]
    public void ProcessOrder_ValidOrder_ReturnsTrue()
    {
        // Arrange - Valmistele mockit palauttamaan onnistunut tulos
        _inventoryMock.Setup(x => x.CheckStock(It.IsAny<int>(), It.IsAny<int>()))
                      .Returns(true);
        _paymentMock.Setup(x => x.ProcessPayment(It.IsAny<int>(), It.IsAny<decimal>()))
                    .Returns(true);
        
        var order = CreateTestOrder();
        
        // Act
        bool result = _orderService.ProcessOrder(order);
        
        // Assert - Tarkista paluuarvo
        Assert.True(result);
        
        // Verify - Varmista että metodeja kutsuttiin oikein
        _inventoryMock.Verify(x => x.CheckStock(456, 2), Times.Once);
        _paymentMock.Verify(x => x.ProcessPayment(123, 100m), Times.Once);
        _inventoryMock.Verify(x => x.ReduceStock(456, 2), Times.Once);
        _notificationMock.Verify(x => x.SendOrderConfirmation(123, It.IsAny<int>()), Times.Once);
    }

    /// <summary>
    /// Esimerkki 2: Varasto lopussa - tilaus epäonnistuu.
    /// 
    /// Tämä testi näyttää miten testataan virhetilannetta:
    /// - CheckStock palauttaa false
    /// - ProcessOrder palauttaa false
    /// - Maksua EI yritetä (Times.Never)
    /// </summary>
    [Fact]
    public void ProcessOrder_OutOfStock_ReturnsFalse()
    {
        // Arrange - Varasto palauttaa false
        _inventoryMock.Setup(x => x.CheckStock(It.IsAny<int>(), It.IsAny<int>()))
                      .Returns(false);
        
        var order = CreateTestOrder();
        
        // Act
        bool result = _orderService.ProcessOrder(order);
        
        // Assert
        Assert.False(result);
        
        // Verify - Maksua EI saa yrittää kun varasto on loppu!
        _paymentMock.Verify(x => x.ProcessPayment(It.IsAny<int>(), It.IsAny<decimal>()), Times.Never);
        _inventoryMock.Verify(x => x.ReduceStock(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        
        // Virheilmoitus lähetetään
        _notificationMock.Verify(x => x.SendErrorNotification(123, "Out of stock"), Times.Once);
    }

    /// <summary>
    /// Esimerkki 3: Poikkeustestaus - virheellinen määrä.
    /// 
    /// Tämä testi näyttää miten testataan että metodi heittää poikkeuksen.
    /// </summary>
    [Fact]
    public void ProcessOrder_ZeroQuantity_ThrowsArgumentException()
    {
        // Arrange
        var order = CreateTestOrder(quantity: 0);
        
        // Act & Assert - Odotetaan ArgumentException
        Assert.Throws<ArgumentException>(() => _orderService.ProcessOrder(order));
    }

    #endregion

    #region TEHTÄVÄ: Kirjoita nämä testit!

    // ============================================================
    // TODO 1: ProcessOrder_PaymentFails_ReturnsFalse
    // ============================================================
    // Skenaario: Varasto OK, mutta maksu epäonnistuu
    // - CheckStock palauttaa true
    // - ProcessPayment palauttaa false
    // Odotukset:
    // - ProcessOrder palauttaa false
    // - Varastoa EI vähennetä (Times.Never)
    // - Virheilmoitus lähetetään
    //
    // KIRJOITA TESTI TÄHÄN:
    
    [Fact]
    public void ProcessOrder_PaymentFails_ReturnsFalse()
    {
        // TODO: Toteuta testi!
        // Vinkki: Katso mallia testistä ProcessOrder_OutOfStock_ReturnsFalse
        
        // Arrange
        
        // Act
        
        // Assert
        
        throw new NotImplementedException("Kirjoita testi!");
    }

    // ============================================================
    // TODO 2: ProcessOrder_NegativePrice_ThrowsArgumentException
    // ============================================================
    // Skenaario: Tilauksen hinta on negatiivinen
    // Odotukset:
    // - Heittää ArgumentException
    //
    // KIRJOITA TESTI TÄHÄN:
    
    [Fact]
    public void ProcessOrder_NegativePrice_ThrowsArgumentException()
    {
        // TODO: Toteuta testi!
        
        throw new NotImplementedException("Kirjoita testi!");
    }

    // ============================================================
    // TODO 3: ProcessOrder_NullOrder_ThrowsArgumentNullException
    // ============================================================
    // Skenaario: Order on null
    // Odotukset:
    // - Heittää ArgumentNullException
    //
    // KIRJOITA TESTI TÄHÄN:
    
    [Fact]
    public void ProcessOrder_NullOrder_ThrowsArgumentNullException()
    {
        // TODO: Toteuta testi!
        
        throw new NotImplementedException("Kirjoita testi!");
    }

    // ============================================================
    // TODO 4: CancelOrder_ValidOrder_RefundsPaymentAndRestoresStock
    // ============================================================
    // Skenaario: Peruutetaan olemassa oleva tilaus
    // - Ensin ProcessOrder onnistuneesti
    // - Sitten CancelOrder
    // Odotukset:
    // - CancelOrder palauttaa true
    // - RefundPayment kutsutaan
    // - AddStock kutsutaan
    // - SendCancellationConfirmation kutsutaan
    //
    // KIRJOITA TESTI TÄHÄN:
    
    [Fact]
    public void CancelOrder_ValidOrder_RefundsPaymentAndRestoresStock()
    {
        // TODO: Toteuta testi!
        // Vinkki: Ensin tee tilaus (ProcessOrder), sitten peruuta se (CancelOrder)
        
        throw new NotImplementedException("Kirjoita testi!");
    }

    // ============================================================
    // TODO 5: CancelOrder_NonExistingOrder_ReturnsFalse
    // ============================================================
    // Skenaario: Yritetään peruuttaa tilausta jota ei ole olemassa
    // Odotukset:
    // - CancelOrder palauttaa false
    // - RefundPayment EI kutsuta
    //
    // KIRJOITA TESTI TÄHÄN:
    
    [Fact]
    public void CancelOrder_NonExistingOrder_ReturnsFalse()
    {
        // TODO: Toteuta testi!
        
        throw new NotImplementedException("Kirjoita testi!");
    }

    #endregion

    #region BONUSTEHTÄVÄT (valinnainen)

    // ============================================================
    // BONUS 1: CalculateOrderTotal_WithDiscount_CalculatesCorrectly
    // ============================================================
    // Testaa alennuslaskentaa useilla arvoilla käyttäen [Theory] ja [InlineData]
    // Esim: 100€ * 2kpl = 200€, 10% alennus = 180€
    //
    // KIRJOITA TESTI TÄHÄN:
    
    [Theory]
    [InlineData(100, 2, 0, 200)]      // Ei alennusta
    [InlineData(100, 2, 10, 180)]     // 10% alennus
    [InlineData(50, 4, 25, 150)]      // 25% alennus
    [InlineData(100, 1, 100, 0)]      // 100% alennus (ilmainen)
    public void CalculateOrderTotal_WithDiscount_CalculatesCorrectly(
        decimal unitPrice, int quantity, decimal discountPercent, decimal expected)
    {
        // TODO: Toteuta testi!
        
        throw new NotImplementedException("Kirjoita testi!");
    }

    // ============================================================
    // BONUS 2: CalculateOrderTotal_InvalidDiscountPercent_ThrowsArgumentException
    // ============================================================
    // Testaa virheellisiä alennusprosentteja (esim. -10, 110)
    //
    // KIRJOITA TESTI TÄHÄN:
    
    [Theory]
    [InlineData(-10)]
    [InlineData(110)]
    [InlineData(-1)]
    [InlineData(101)]
    public void CalculateOrderTotal_InvalidDiscountPercent_ThrowsArgumentException(decimal discountPercent)
    {
        // TODO: Toteuta testi!
        
        throw new NotImplementedException("Kirjoita testi!");
    }

    #endregion
}
