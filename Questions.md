# Olioiden testaaminen - Teoriakysymykset

Vastaa kysymyksiin suoraan tähän tiedostoon. Kirjoita vastauksesi `VASTAUS:`-kohtiin.

---

## 1. Tight Coupling (Tiukka kytkentä)

### 1.1 Mitä on tight coupling?
Selitä omin sanoin: Mitä tarkoittaa "tight coupling" olio-ohjelmoinnissa?

**VASTAUS:**


### 1.2 Miksi tight coupling on ongelma testauksessa?
Aja testit komennolla `dotnet test OrderSystem.Tests` ja katso mitä tapahtuu.
Anna vähintään 3 syytä miksi tiukasti kytkettyä koodia on vaikea testata.

**VASTAUS:**


### 1.3 Esimerkki ongelmasta
Katso `OrderSystem/Services/OrderService.cs` -tiedostoa. Mitkä rivit aiheuttavat tight coupling -ongelman?

**VASTAUS:**


---

## 2. Interfacet (Rajapinnat)

### 2.1 Mikä on interface?
Selitä lyhyesti: Mikä on interface C#:ssa ja mikä on sen tarkoitus?

**VASTAUS:**


### 2.2 Miten interface ratkaisee testausongelman?
Selitä miten interface mahdollistaa mockaamisen. Miksi konkreettista luokkaa on vaikeampi mockata kuin interfacea?

**VASTAUS:**


### 2.3 Interface vs luokka
Mitä eroa on näillä kahdella rivillä testattavuuden kannalta?
```csharp
// Vaihtoehto A
private PaymentService _paymentService;

// Vaihtoehto B
private IPaymentService _paymentService;
```

**VASTAUS:**


---

## 3. Dependency Injection (Riippuvuusinjektio)

### 3.1 Mitä on Dependency Injection?
Selitä omin sanoin: Mitä tarkoittaa "Dependency Injection"?

**VASTAUS:**


### 3.2 Constructor Injection
Miksi riippuvuudet kannattaa antaa konstruktorissa eikä luoda `new`:llä metodin sisällä?

**VASTAUS:**


### 3.3 Tunnista ero
Vertaa näitä kahta tapaa. Kumpi on parempi testattavuuden kannalta ja miksi?

```csharp
// Tapa A
public class OrderService
{
    private PaymentService _payment = new PaymentService();
}

// Tapa B
public class OrderService
{
    private readonly IPaymentService _payment;
    
    public OrderService(IPaymentService payment)
    {
        _payment = payment;
    }
}
```

**VASTAUS:**


---

## 4. Mocking (Mockaaminen)

### 4.1 Mikä on mock?
Selitä omin sanoin: Mikä on mock-objekti ja mihin sitä käytetään?

**VASTAUS:**


### 4.2 Milloin mockata?
Anna 3 esimerkkiä asioista, jotka pitäisi mockata testeissä. Miksi juuri nämä?

**VASTAUS:**


### 4.3 Milloin EI mockata?
Anna 2 esimerkkiä asioista, joita EI kannata mockata. Miksi?

**VASTAUS:**


---

## 5. Moq-kirjasto

### 5.1 Setup vs Verify
Selitä ero näiden välillä:
- `mock.Setup(x => x.Method()).Returns(value)`
- `mock.Verify(x => x.Method(), Times.Once)`

Milloin käytät kumpaakin?

**VASTAUS:**


### 5.2 It.IsAny<T>()
Mitä tekee `It.IsAny<int>()` ja milloin sitä käyttäisit?

**VASTAUS:**


### 5.3 Times-luokka
Selitä mitä nämä tekevät:
- `Times.Once`
- `Times.Never`
- `Times.Exactly(3)`

**VASTAUS:**


---

## 6. Käytännön analyysi

### 6.1 Analysoi koodia
Katso tätä koodia ja vastaa kysymyksiin:

```csharp
public class ReportService
{
    private DatabaseService _db = new DatabaseService();
    private EmailService _email = new EmailService();
    
    public void GenerateAndSendReport(int userId)
    {
        var data = _db.GetUserData(userId);
        var report = CreateReport(data);
        _email.SendEmail(userId, report);
    }
}
```

a) Mitkä ovat tämän koodin ongelmat testattavuuden kannalta?

**VASTAUS:**


b) Miten refaktoroisit tämän koodin testattavaksi? (Mitä interfaceja loisit ja miten muuttaisit konstruktoria?)

**VASTAUS:**


---


## Palautus

Kun olet vastannut kaikkiin kysymyksiin:
1. Tallenna tämä tiedosto
2. Palauta se osana tehtäväpakettia
