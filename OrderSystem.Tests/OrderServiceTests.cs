using OrderSystem.Models;
using OrderSystem.Services;
using Xunit;

namespace OrderSystem.Tests;

/// <summary>
/// ⚠️ TIGHT COUPLING -ONGELMA DEMONSTROITUNA ⚠️
/// 
/// Tämä testiprojekti näyttää miksi OrderSystem-projektin koodia on VAIKEA testata.
/// 
/// Kokeile ajaa nämä testit ja huomaa ongelmat:
/// 1. Testit ovat HITAITA (Thread.Sleep riippuvuuksissa)
/// 2. Testit TULOSTUVAT konsoliin (oikeat palvelut toimivat)
/// 3. Testit EIVÄT OLE ERISTETTYJÄ (riippuvat "tietokannasta")
/// 4. Et voi testata virhetilanteita helposti
/// 
/// Käynnistä testit komennolla: dotnet test OrderSystem.Tests
/// </summary>
public class OrderServiceTests
{
    /// <summary>
    /// ONGELMA 1: Tämä testi on HIDAS!
    /// 
    /// Katso kuinka kauan testi kestää - PaymentService ja InventoryService
    /// sisältävät Thread.Sleep() -kutsuja jotka simuloivat oikeita palveluja.
    /// 
    /// Oikeassa maailmassa nämä olisivat tietokantakutsuja tai API-kutsuja,
    /// jotka kestäisivät vielä kauemmin.
    /// </summary>
    [Fact]
    public void ProcessOrder_DemonstraatioHitaudestaJaSivuVaikutuksista()
    {
        // Arrange
        var orderService = new OrderService();
        var order = new Order
        {
            CustomerId = 1,        // Asiakkaalla on rahaa (1000€)
            ProductId = 1,         // Tuote on varastossa (100kpl)
            Quantity = 2,
            TotalPrice = 100m
        };
        
        // Act
        // HUOMAA: Tämä kestää kauan koska oikeat palvelut suoritetaan!
        // Konsoliin tulee viestejä kuten "[PaymentService] Veloitettu..."
        bool result = orderService.ProcessOrder(order);
        
        // Assert
        Assert.True(result);
        
        // ONGELMA: Emme tiedä mitä oikeasti tapahtui!
        // - Veloitettiinko oikeasti rahaa?
        // - Vähennettiinkö varastoa?
        // - Emme voi tarkistaa koska emme pääse käsiksi palveluihin!
    }

    /// <summary>
    /// ONGELMA 2: Miten testata "varasto lopussa" -tilannetta?
    /// 
    /// Emme voi kontrolloida InventoryService:n käyttäytymistä!
    /// Meidän täytyy tietää mikä tuote on "loppu" testidatassa.
    /// </summary>
    [Fact]
    public void ProcessOrder_VarastoLopussa_PalautaaFalse()
    {
        // Arrange
        var orderService = new OrderService();
        var order = new Order
        {
            CustomerId = 1,
            ProductId = 3,         // Tuote 3 on "loppu" testidatassa (0 kpl)
            Quantity = 1,
            TotalPrice = 50m
        };
        
        // Act
        bool result = orderService.ProcessOrder(order);
        
        // Assert
        Assert.False(result);
        
        // ONGELMA: Testi riippuu kovakoodatusta testidatasta!
        // Jos joku muuttaa InventoryService:n dataa, testi hajoaa.
        // Emme voi "mockata" varastoa tyhjäksi.
    }

    /// <summary>
    /// ONGELMA 3: Miten testata "maksu epäonnistuu" -tilannetta?
    /// 
    /// Emme voi kontrolloida PaymentService:n käyttäytymistä!
    /// Meidän täytyy tietää kenellä asiakkaalla "ei ole rahaa".
    /// </summary>
    [Fact]
    public void ProcessOrder_MaksuEpaonnistuu_PalautaaFalse()
    {
        // Arrange
        var orderService = new OrderService();
        var order = new Order
        {
            CustomerId = 999,      // Asiakas 999 ei ole "tietokannassa"
            ProductId = 1,
            Quantity = 1,
            TotalPrice = 50m
        };
        
        // Act
        bool result = orderService.ProcessOrder(order);
        
        // Assert
        Assert.False(result);
        
        // ONGELMA: Emme voi testata tilannetta jossa
        // - Asiakkaalla on tili mutta ei tarpeeksi rahaa
        // - Maksupalvelu on tilapäisesti pois käytöstä
        // - Verkkovirhe tapahtuu
        // 
        // Koska emme voi "mockata" PaymentService:ä!
    }

    /// <summary>
    /// ONGELMA 4: Testit eivät ole eristettyjä!
    /// 
    /// Tämä testi muuttaa "tietokannan" tilaa (vähentää varastoa).
    /// Seuraavat testit näkevät muuttuneen tilan.
    /// </summary>
    [Fact]
    public void ProcessOrder_MuuttaaTietokantaaTilaa()
    {
        // Arrange
        var orderService = new OrderService();
        var order = new Order
        {
            CustomerId = 1,
            ProductId = 2,         // Tuote 2: 50 kpl varastossa
            Quantity = 50,         // Ostetaan kaikki!
            TotalPrice = 1000m
        };
        
        // Act
        bool result = orderService.ProcessOrder(order);
        
        // Assert
        Assert.True(result);
        
        // ONGELMA: Nyt tuote 2 on "loppu" tässä OrderService-instanssissa!
        // Jos testit ajetaan tietyssä järjestyksessä, ne voivat vaikuttaa toisiinsa.
        // 
        // Yksikkötestien pitäisi olla RIIPPUMATTOMIA toisistaan!
    }

    /// <summary>
    /// ONGELMA 5: Emme voi tarkistaa kutsuttiinko palveluja oikein
    /// 
    /// Moq:n Verify() ei toimi, koska meillä ei ole mock-objekteja!
    /// </summary>
    [Fact]
    public void ProcessOrder_EmmeVoiVerifioida()
    {
        // Arrange
        var orderService = new OrderService();
        var order = new Order
        {
            CustomerId = 1,
            ProductId = 1,
            Quantity = 1,
            TotalPrice = 50m
        };
        
        // Act
        bool result = orderService.ProcessOrder(order);
        
        // Assert
        Assert.True(result);
        
        // ONGELMA: Haluaisimme varmistaa että:
        // 
        // paymentMock.Verify(x => x.ProcessPayment(1, 50m), Times.Once);
        // inventoryMock.Verify(x => x.ReduceStock(1, 1), Times.Once);
        //
        // MUTTA EMME VOI, koska meillä ei ole mock-objekteja!
        // OrderService luo PaymentService:n ja InventoryService:n ITSE.
    }

    /// <summary>
    /// YRITYS MOCKATA - EI TOIMI!
    /// 
    /// Tämä esimerkki näyttää mitä tapahtuu kun yrität mockata.
    /// </summary>
    [Fact]
    public void DemonstraatioMockausEiToimi()
    {
        // Moq vaatii INTERFACEN mockaamiseen
        // Meillä on vain konkreettinen luokka PaymentService
        
        // Tämä EI TOIMI:
        // var paymentMock = new Mock<PaymentService>();  // ❌ Moq ei voi mockata konkreettista luokkaa
        
        // Tämä TOIMISI jos meillä olisi interface:
        // var paymentMock = new Mock<IPaymentService>(); // ✅ Toimii!
        
        // Mutta OrderService ei käytä interfacea, joten emme voi antaa mockia sille!
        
        // Katso OrderSystem.Refactored -projekti nähdäksesi miten tämä ratkaistaan.
        
        Assert.True(true); // Testi menee läpi, mutta se ei testaa mitään oikeasti
    }
}

/// <summary>
/// YHTEENVETO: Miksi tight coupling on ongelma?
/// 
/// 1. HITAUS: Testit käyttävät oikeita palveluja (tietokanta, API)
/// 2. SIVUVAIKUTUKSET: Testit muuttavat järjestelmän tilaa
/// 3. EI ERISTETTY: Testit riippuvat ulkoisista järjestelmistä
/// 4. EI TOISTETTAVA: Sama testi voi antaa eri tuloksen
/// 5. EI KONTROLLOITAVISSA: Et voi testata virhetilanteita
/// 6. EI VERIFIOITAVISSA: Et voi tarkistaa mitä kutsuttiin
/// 
/// RATKAISU: Katso OrderSystem.Refactored -projekti!
/// - Käytä interfaceja (IPaymentService, IInventoryService)
/// - Käytä Dependency Injection -mallia
/// - Nyt voit mockata riippuvuudet!
/// </summary>
public class TightCouplingYhteenveto { }
