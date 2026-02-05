# Yksikkötestaus - Olioiden testaaminen ja mockaaminen

Tämä harjoitus on jatko [UnitTestingBasics](../UnitTestingBasics/README.md)-tehtävälle. Opit testaamaan luokkia, joilla on riippuvuuksia muihin luokkiin, käyttäen **interfaceja** ja **Moq**-mockauskirjastoa.

## Esitiedot

Ennen tätä harjoitusta sinun tulisi hallita:
- Yksikkötestauksen perusteet (xUnit, AAA-malli, Assert)
- TDD-periaatteet (RED-GREEN-REFACTOR)
- Interfacet C#:ssa

## Tavoitteet

Tämän harjoituksen jälkeen osaat:
- Tunnistaa **tight coupling** -ongelman ja ymmärtää miksi se vaikeuttaa testausta
- Refaktoroida koodin käyttämään **interfaceja** ja **dependency injectionia**
- Käyttää **Moq**-kirjastoa riippuvuuksien mockaamiseen
- Kirjoittaa testejä luokille, joilla on ulkoisia riippuvuuksia
- Käyttää `Setup`, `Returns` ja `Verify` -metodeja

## Tehtävän rakenne

| Osa | Aihe | Kesto | Tyyppi |
|-----|------|-------|--------|
| OSA 1 | Ongelma - Tight Coupling |  Ohjattu analyysi |
| OSA 2 | Ratkaisu - Interfacet ja DI | Ohjattu refaktorointi |
| OSA 3 | Mockaaminen Moq:lla  | Ohjattu + harjoitus |
| OSA 4 | Soveltava harjoitus  | Itsenäinen |
| OSA 5 | Teoria | Kysymykset |


---

## Aloitus

### 1. Avaa projekti

**Visual Studiossa:**
1. Avaa `UnitTestingObjects.sln` -tiedosto
2. Solution Explorer näyttää useita projekteja:
   - `OrderSystem` - Huono esimerkki (tight coupling)
   - `OrderSystem.Tests` - Testiprojekti joka demonstroi ongelmia
   - `OrderSystem.Refactored` - Hyvä esimerkki (interfacet)
   - `OrderSystem.Refactored.Tests` - Testiprojekti (mockauksen harjoittelu)
   - `ShoppingCart` - Soveltava harjoitus

**TAI Komentoriviltä:**
```bash
cd Assigments/UnitTestingObjects
dotnet build
```

### 2. Tutustu projekteihin

Käy läpi projektit tässä järjestyksessä - ne kertovat tarinan huonosta koodista hyvään!

---

## OSA 1: Ongelma - Miksi koodi on vaikea testata? 

### Tavoite

Ymmärtää miksi **tight coupling** (tiukka kytkentä) tekee koodista vaikean testata.

### Tehtävä 1.1: Tutustu ongelmakoodiin

Avaa projekti `OrderSystem` ja tutustu tiedostoihin:

```
OrderSystem/
├── Models/
│   └── Order.cs           # Tilausmalli
└── Services/
    ├── OrderService.cs    # Pääluokka (HUONO!)
    ├── PaymentService.cs  # Maksupalvelu
    └── InventoryService.cs # Varastopalvelu
```

**Avaa `OrderService.cs` ja tutki koodia:**

```csharp
public class OrderService
{
    // ONGELMA: Riippuvuudet luodaan suoraan luokan sisällä!
    private PaymentService _paymentService = new PaymentService();
    private InventoryService _inventoryService = new InventoryService();
    
    public bool ProcessOrder(Order order)
    {
        // Tarkista varasto
        if (!_inventoryService.CheckStock(order.ProductId, order.Quantity))
            return false;
            
        // Veloita maksu
        if (!_paymentService.ProcessPayment(order.CustomerId, order.TotalPrice))
            return false;
            
        // Vähennä varastosta
        _inventoryService.ReduceStock(order.ProductId, order.Quantity);
        return true;
    }
}
```

### Tehtävä 1.2: Aja testit ja näe ongelmat

Avaa projekti `OrderSystem.Tests` ja tutki testejä. Sitten aja testit:

```bash
dotnet test OrderSystem.Tests --verbosity normal
```

**Huomaa:**
- Testit ovat **hitaita** (Thread.Sleep simuloi oikeita palveluja)
- Konsoliin tulostuu viestejä (oikeat palvelut toimivat!)
- Testit muuttavat "tietokannan" tilaa

**Ongelmat joita testit demonstroivat:**

1. **Et voi kontrolloida `PaymentService`:n käyttäytymistä**
   - Miten testata "maksu epäonnistuu"? Pitää tietää kuka asiakas ei ole datassa!

2. **Et voi kontrolloida `InventoryService`:n käyttäytymistä**
   - Miten testata "varasto lopussa"? Pitää tietää mikä tuote on loppu datassa!

3. **Testi on hidas ja epäluotettava**
   - Riippuu kovakoodatusta testidatasta
   - Ei ole eristetty tai toistettava

4. **Et voi mockata tai verifioida**
   - Moq vaatii interfacen - meillä on konkreettinen luokka!

### Tehtävä 1.3: Tunnista ongelma

Tutki `OrderSystem.Tests/OrderServiceTests.cs` -tiedostoa. Lue kommentit jokaisessa testissä.

### Tight Coupling -ongelma

```
┌─────────────────┐
│  OrderService   │
│                 │
│  ┌───────────┐  │     Luodaan suoraan
│  │ new       │──┼────► PaymentService
│  │ Payment   │  │     (oikea toteutus)
│  │ Service() │  │
│  └───────────┘  │
│                 │
│  ┌───────────┐  │     Luodaan suoraan
│  │ new       │──┼────► InventoryService
│  │ Inventory │  │     (oikea toteutus)
│  │ Service() │  │
│  └───────────┘  │
│                 │
└─────────────────┘

ONGELMA: OrderService päättää ITSE mitä luokkia käyttää.
         Testikoodi ei voi vaihtaa niitä!
```

---

## OSA 2: Ratkaisu - Interfacet ja Dependency Injection 

### Tavoite

Oppia miten **interfacet** ja **dependency injection** ratkaisevat testattavuusongelman.

### Tehtävä 2.1: Tutustu refaktoroituun koodiin

Avaa projekti `OrderSystem.Refactored` ja tutki rakennetta:

```
OrderSystem.Refactored/
├── Models/
│   └── Order.cs
└── Services/
    ├── Interfaces/
    │   ├── IPaymentService.cs    # UUSI: Interface!
    │   ├── IInventoryService.cs  # UUSI: Interface!
    │   └── INotificationService.cs
    ├── OrderService.cs           # Refaktoroitu versio
    ├── PaymentService.cs
    ├── InventoryService.cs
    └── NotificationService.cs
```

### Tehtävä 2.2: Tutki interfaceja

**Avaa `IPaymentService.cs`:**

```csharp
public interface IPaymentService
{
    bool ProcessPayment(int customerId, decimal amount);
    bool RefundPayment(int customerId, decimal amount);
}
```

**Avaa `IInventoryService.cs`:**

```csharp
public interface IInventoryService
{
    bool CheckStock(int productId, int quantity);
    void ReduceStock(int productId, int quantity);
    void AddStock(int productId, int quantity);
}
```

### Tehtävä 2.3: Tutki refaktoroitua OrderService:ä

**Avaa `OrderService.cs` (refaktoroitu):**

```csharp
public class OrderService
{
    // Riippuvuudet ovat nyt INTERFACEJA!
    private readonly IPaymentService _paymentService;
    private readonly IInventoryService _inventoryService;
    private readonly INotificationService _notificationService;
    
    // Dependency Injection: riippuvuudet annetaan konstruktorissa
    public OrderService(
        IPaymentService paymentService, 
        IInventoryService inventoryService,
        INotificationService notificationService)
    {
        _paymentService = paymentService;
        _inventoryService = inventoryService;
        _notificationService = notificationService;
    }
    
    public bool ProcessOrder(Order order)
    {
        // Sama logiikka, mutta nyt käyttää interfaceja!
        if (!_inventoryService.CheckStock(order.ProductId, order.Quantity))
            return false;
            
        if (!_paymentService.ProcessPayment(order.CustomerId, order.TotalPrice))
            return false;
            
        _inventoryService.ReduceStock(order.ProductId, order.Quantity);
        _notificationService.SendOrderConfirmation(order.CustomerId, order.Id);
        return true;
    }
    
    // Muut metodit...
}
```

### Miksi tämä on parempi?

```
┌─────────────────────┐
│    OrderService     │
│                     │
│  IPaymentService ◄──┼────┐
│  IInventoryService◄─┼────┤  Injektoidaan
│  INotification... ◄─┼────┤  ulkopuolelta
│                     │    │
└─────────────────────┘    │
                           │
        ┌──────────────────┴──────────────────┐
        │                                     │
        ▼                                     ▼
┌───────────────┐                    ┌───────────────┐
│   Tuotanto:   │                    │    Testi:     │
│               │                    │               │
│ PaymentService│                    │ Mock<IPayment │
│ (oikea)       │                    │ Service>      │
└───────────────┘                    └───────────────┘

RATKAISU: OrderService EI päätä mitä luokkia käyttää.
          Kutsujakoodi päättää - voi antaa mockin!
```

### Tehtävä 2.4: Ymmärrä ero


| Ominaisuus | Tight Coupling (huono) | Dependency Injection (hyvä) |
|------------|------------------------|------------------------------|
| Riippuvuudet | Luodaan `new`:llä sisällä | Annetaan konstruktorissa |
| Tyyppi | Konkreettinen luokka | Interface |
| Testattavuus | Vaikea - ei voi mockata | Helppo - voi mockata |
| Joustavuus | Jäykkä | Joustava |

---

## OSA 3: Mockaaminen Moq:lla 

### Tavoite

Oppia käyttämään **Moq**-kirjastoa riippuvuuksien mockaamiseen testeissä.

### Mikä on Mock?

**Mock** on "tekoobjekti", joka korvaa oikean riippuvuuden testissä:
- Voit määrittää mitä se palauttaa
- Voit tarkistaa kutsuttiinko sitä
- Se ei tee oikeita asioita (ei veloita, ei lähetä emailia)

### Moq-perusteet

```csharp
// 1. Luo mock interfacesta
Mock<IPaymentService> mockPayment = new Mock<IPaymentService>();

// 2. Määritä mitä metodi palauttaa (Setup + Returns)
mockPayment.Setup(x => x.ProcessPayment(It.IsAny<int>(), It.IsAny<decimal>()))
           .Returns(true);

// 3. Käytä mockia (.Object antaa itse objektin)
OrderService service = new OrderService(mockPayment.Object, ...);

// 4. Kutsu testattavaa metodia
bool result = service.ProcessOrder(order);

// 5. Varmista että mockia kutsuttiin oikein (Verify)
mockPayment.Verify(x => x.ProcessPayment(123, 100m), Times.Once);
```

### Tehtävä 3.1: Tutustu valmiisiin testeihin

Avaa projekti `OrderSystem.Refactored.Tests` ja tiedosto `OrderServiceTests.cs`.

Tutki valmiita testejä ja ymmärrä miten ne toimivat:

```csharp
[Fact]
public void ProcessOrder_ValidOrder_ReturnsTrue()
{
    // Arrange - Luo mockit
    var paymentMock = new Mock<IPaymentService>();
    var inventoryMock = new Mock<IInventoryService>();
    var notificationMock = new Mock<INotificationService>();
    
    // Määritä mockien käyttäytyminen
    paymentMock.Setup(x => x.ProcessPayment(It.IsAny<int>(), It.IsAny<decimal>()))
               .Returns(true);
    inventoryMock.Setup(x => x.CheckStock(It.IsAny<int>(), It.IsAny<int>()))
                 .Returns(true);
    
    // Luo testattava olio mockeilla
    var orderService = new OrderService(
        paymentMock.Object, 
        inventoryMock.Object,
        notificationMock.Object);
    
    var order = new Order 
    { 
        Id = 1,
        CustomerId = 123,
        ProductId = 456, 
        Quantity = 2, 
        TotalPrice = 100m 
    };
    
    // Act
    bool result = orderService.ProcessOrder(order);
    
    // Assert
    Assert.True(result);
    
    // Varmista että oikeat metodit kutsuttiin
    inventoryMock.Verify(x => x.CheckStock(456, 2), Times.Once);
    paymentMock.Verify(x => x.ProcessPayment(123, 100m), Times.Once);
    inventoryMock.Verify(x => x.ReduceStock(456, 2), Times.Once);
    notificationMock.Verify(x => x.SendOrderConfirmation(123, 1), Times.Once);
}
```

### Tehtävä 3.2: Kirjoita lisää testejä

Avaa `OrderServiceTests.cs` ja kirjoita testit seuraaville skenaarioille:

#### Skenaariot joille kirjoitat testit:

1. **ProcessOrder_OutOfStock_ReturnsFalse**
   - Varasto on loppu (`CheckStock` palauttaa false)
   - `ProcessOrder` palauttaa false
   - Maksua EI yritetä veloittaa

2. **ProcessOrder_PaymentFails_ReturnsFalse**
   - Varasto OK, mutta maksu epäonnistuu
   - `ProcessOrder` palauttaa false
   - Varastoa EI vähennetä

3. **CancelOrder_ValidOrder_RefundsPayment**
   - Peruutetaan olemassa oleva tilaus
   - Maksu palautetaan (`RefundPayment`)
   - Varasto palautetaan (`AddStock`)

4. **ProcessOrder_ZeroQuantity_ThrowsArgumentException**
   - Tilaus, jossa `Quantity = 0`
   - Heittää `ArgumentException`

5. **GetOrderTotal_WithDiscount_CalculatesCorrectly**
   - Testaa alennuslaskentaa

#### Vinkkejä:

**Testaa että metodia EI kutsuttu:**
```csharp
paymentMock.Verify(x => x.ProcessPayment(It.IsAny<int>(), It.IsAny<decimal>()), 
                   Times.Never);
```

**Testaa poikkeusta:**
```csharp
Assert.Throws<ArgumentException>(() => orderService.ProcessOrder(order));
```

**Käytä It.IsAny<T>() kun arvo ei ole tärkeä:**
```csharp
mockService.Setup(x => x.Method(It.IsAny<int>())).Returns(true);
```

**Käytä tarkkaa arvoa kun haluat varmistaa:**
```csharp
mockService.Verify(x => x.Method(123), Times.Once); // Täsmälleen 123
```

### Tehtävä 3.3: Aja testit

```bash
dotnet test
```

**Tavoite:** Vähintään 8 läpäisevää testiä OrderService-luokalle.

### Moq-pikaopas

| Toiminto | Syntaksi | Selitys |
|----------|----------|---------|
| Luo mock | `new Mock<IService>()` | Luo mock-olio |
| Käytä mockia | `mock.Object` | Palauttaa itse mock-objektin |
| Setup | `mock.Setup(x => x.Method(...))` | Määritä metodin käyttäytyminen |
| Returns | `.Returns(value)` | Palauta arvo |
| Throws | `.Throws<Exception>()` | Heitä poikkeus |
| Verify | `mock.Verify(x => x.Method(...))` | Varmista kutsu |
| Times.Once | `Times.Once` | Kutsuttiin kerran |
| Times.Never | `Times.Never` | Ei kutsuttu |
| Times.Exactly(n) | `Times.Exactly(2)` | Kutsuttiin n kertaa |
| It.IsAny<T>() | `It.IsAny<int>()` | Mikä tahansa arvo |
| It.Is<T>(predicate) | `It.Is<int>(x => x > 0)` | Ehdon täyttävä arvo |

---

## OSA 4: Soveltava harjoitus - ShoppingCart 

### Tavoite

Sovella opittuja asioita itsenäisesti.

### Tehtävä 4.1: Tutustu ShoppingCart-projektiin

Avaa projekti `ShoppingCart` ja tutki `ShoppingCartService.cs`:

```csharp
public class ShoppingCartService
{
    // ONGELMA: Tight coupling!
    private ProductService _productService = new ProductService();
    private DiscountService _discountService = new DiscountService();
    private LoggingService _loggingService = new LoggingService();
    
    private List<CartItem> _items = new List<CartItem>();
    
    public void AddItem(int productId, int quantity)
    {
        var product = _productService.GetProduct(productId);
        if (product == null)
            throw new ArgumentException("Product not found");
            
        if (product.StockQuantity < quantity)
            throw new InvalidOperationException("Not enough stock");
            
        _items.Add(new CartItem 
        { 
            ProductId = productId, 
            ProductName = product.Name,
            UnitPrice = product.Price,
            Quantity = quantity 
        });
        
        _loggingService.Log($"Added {quantity}x {product.Name} to cart");
    }
    
    public decimal CalculateTotal(string discountCode = null)
    {
        decimal subtotal = _items.Sum(i => i.UnitPrice * i.Quantity);
        
        if (!string.IsNullOrEmpty(discountCode))
        {
            var discount = _discountService.GetDiscount(discountCode);
            if (discount != null)
            {
                subtotal -= subtotal * (discount.Percentage / 100m);
            }
        }
        
        return subtotal;
    }
    
    // ... muut metodit
}
```

### Tehtävä 4.2: Refaktoroi koodi

Luo seuraavat interfacet ja refaktoroi `ShoppingCartService`:

1. **Luo interface `IProductService`:**
   ```csharp
   public interface IProductService
   {
       Product GetProduct(int productId);
       bool IsInStock(int productId, int quantity);
   }
   ```

2. **Luo interface `IDiscountService`:**
   ```csharp
   public interface IDiscountService
   {
       Discount GetDiscount(string code);
       bool IsValidCode(string code);
   }
   ```

3. **Luo interface `ILogger`:**
   ```csharp
   public interface ILogger
   {
       void Log(string message);
       void LogError(string message, Exception ex);
   }
   ```

4. **Refaktoroi `ShoppingCartService`:**
   - Muuta riippuvuudet interfaceiksi
   - Lisää konstruktori, joka ottaa riippuvuudet vastaan
   - Älä muuta metodien logiikkaa!

### Tehtävä 4.3: Luo testiprojekti

1. Luo uusi xUnit-testiprojekti: `ShoppingCart.Tests`
2. Lisää viittaus `ShoppingCart`-projektiin
3. Asenna Moq: `dotnet add package Moq`

### Tehtävä 4.4: Kirjoita testit

Kirjoita vähintään **10 testiä** seuraaville skenaarioille:

**AddItem-metodille:**
- [ ] Tuote löytyy ja varastossa on tarpeeksi → lisätään koriin
- [ ] Tuotetta ei löydy → heittää `ArgumentException`
- [ ] Varastossa ei ole tarpeeksi → heittää `InvalidOperationException`
- [ ] Tarkista että `Log`-metodia kutsutaan

**CalculateTotal-metodille:**
- [ ] Tyhjä kori → palauttaa 0
- [ ] Kori ilman alennusta → palauttaa oikean summan
- [ ] Kori alennuskoodilla → soveltaa alennuksen
- [ ] Virheellinen alennuskoodi → ei sovella alennusta

**RemoveItem-metodille:**
- [ ] Poistaa olemassa olevan tuotteen
- [ ] Yrittää poistaa tuotetta jota ei ole → sopiva käsittely

**ClearCart-metodille:**
- [ ] Tyhjentää korin

### Tehtävä 4.5: Aja testit

```bash
cd ShoppingCart.Tests
dotnet test
```

**Tavoite:** Vähintään 10 läpäisevää testiä!

---

## OSA 5: Teoria 

### Tehtävä 5.1: Vastaa teoriakysymyksiin

Avaa tiedosto [Questions.md](Questions.md) ja vastaa kysymyksiin suoraan siihen. Kirjoita vastauksesi `VASTAUS:`-kohtiin.

---

## Testien ajaminen

**Kaikki testit:**
```bash
dotnet test
```

**Vain tietty projekti:**
```bash
dotnet test OrderSystem.Refactored.Tests
```

**Verbose-tila (näyttää testin nimet):**
```bash
dotnet test --logger "console;verbosity=detailed"
```

---

## Palauttaminen

Palauta koko `UnitTestingObjects`-kansio (zip-pakattuna).

**Varmista että:**
- [ ] Kaikki testit menevät läpi: `dotnet test`
- [ ] OrderService-testejä vähintään 8 kpl
- [ ] ShoppingCart on refaktoroitu
- [ ] ShoppingCart-testejä vähintään 10 kpl
- [ ] Teoriakysymyksiin vastattu (`Questions.md`)

---

## Arviointiperusteet

### Hyväksytty 
- [ ] OSA 1-3 suoritettu
- [ ] Vähintään 8 testiä OrderServicelle
- [ ] Testit menevät läpi

### Hyvä 
- [ ] Edellä mainitut +
- [ ] OSA 4 aloitettu (ShoppingCart refaktoroitu)
- [ ] Vähintään 15 testiä yhteensä
- [ ] Teoriakysymyksiin vastattu

### Kiitettävä 
- [ ] Kaikki osat suoritettu
- [ ] Vähintään 25 testiä yhteensä
- [ ] `[Theory]` ja `[InlineData]` käytössä
- [ ] Koodi on siistiä ja hyvin dokumentoitua
- [ ] Erinomaiset vastaukset teoriakysymyksiin

---

## Hyödyllisiä linkkejä

### Wiki-materiaalit
- [Yksikkötestaus - Teoria](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/UnitTesting/Unit-Testing.md)
- [Mocking-esimerkit](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/UnitTesting/Unit-Testing-Examples.md)
- [Dependency Injection](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/04-Advanced/Dependency-Injection.md) - DI ja DIP
- [Interfaces](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/fin/02-OOP-Concepts/Interfaces.md)
- [SOLID-periaatteet](https://github.com/xamk-mire/Xamk-wiki/blob/main/Programming-guidelines/SOLID.md)

### Ulkoiset resurssit
- [Moq dokumentaatio](https://github.com/moq/moq4)
- [Moq Quickstart](https://github.com/moq/moq4/wiki/Quickstart)
- [Microsoft: Dependency Injection](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection)

---

## Tuki ja kysymykset

Jos tarvitset apua:
1. Tarkista wiki-materiaalit
2. Katso Moq-dokumentaatio
3. Kysy luokkakavereilta tai opettajalta

---

