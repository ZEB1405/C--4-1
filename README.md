# Designprinsipper, Layered Architecture og MVC

En kort jukselapp for å skrive kode som er gjenbrukbar, forståelig og enkel å vedlikeholde.

## Hva er et designprinsipp?

Et designprinsipp er en retningslinje for hvordan kode bør struktureres. Målet er blant annet:

- **Gjenbruk:** samme logikk kan brukes flere steder.
- **Vedlikehold:** en endring gjøres på ett tydelig sted.
- **Modularitet:** deler av programmet kan byttes ut eller testes separat.
- **Separation of concerns:** hver del har ett hovedansvar.

Et lite eksempel på gjenbruk:

```csharp
public decimal CalculateTax(decimal price)
{
    return price * 0.25m;
}
```

## Layered Architecture

Layered Architecture deler applikasjonen inn i lag. Et vanlig oppsett er:

| Lag              | Ansvar                       | Skal ikke gjøre              |
| ---------------- | ---------------------------- | ---------------------------- |
| Presentasjon     | Ta imot input og vise output | Inneholde forretningsregler  |
| Forretning / BLL | Validere og behandle regler  | Vite hvordan data vises      |
| Data / DAL       | Hente og lagre data          | Bestemme brukergrensesnittet |

Vanlig flyt:

```text
Bruker -> Presentasjon -> Forretning -> Data
Bruker <- Presentasjon <- Forretning <- Data
```

### Fordeler

- Endringer i databasen trenger ikke endre visningen.
- Forretningsregler kan testes uten konsoll eller database.
- Koden blir lettere å lese når ansvarene er tydelige.

## MVC

MVC er et designmønster som skiller tre roller:

| Del            | Ansvar                                     |
| -------------- | ------------------------------------------ |
| **Model**      | Representerer data, for eksempel `Product` |
| **View**       | Viser data til brukeren                    |
| **Controller** | Tar imot input og koordinerer arbeidet     |

I en større applikasjon brukes MVC ofte sammen med lagdelt arkitektur:

```text
Controller -> Service (BLL) -> Repository (DAL)
     |
    View
```

Controlleren bør koordinere, ikke inneholde alle reglene. Servicen bør heller ikke skrive direkte til konsollen.

## Eksempel i `Program.cs`

Eksemplet i prosjektet demonstrerer hele flyten:

1. `Program` samler input fra brukeren.
2. `ProductController` sender produkt-ID-en videre.
3. `ProductService` håndterer forretningsregler.
4. `ProductRepository` henter produktet.
5. `ProductView` skriver resultatet.

Kjør programmet med:

```bash
dotnet run
```

Skriv for eksempel `1`, `2` eller `3`. Skriv `0` for å avslutte.

## Viktige huskeregler

- Hold hvert ansvar så tydelig og lite som mulig.
- Unngå å kopiere samme forretningslogikk flere steder.
- Bruk interfaces når en avhengighet bør kunne byttes ut eller mockes i tester.
- Valider brukerinput nær presentasjonslaget.
- Valider forretningsregler i forretningslaget.
- Ikke la DAL eller BLL skrive direkte til brukergrensesnittet.
- MVC er et mønster; Layered Architecture er en måte å organisere hele applikasjonen på.

## Vanlige begreper

- **DAL:** Data Access Layer, laget som snakker med datakilden.
- **BLL:** Business Logic Layer, laget med regler og prosessering.
- **Separation of concerns:** ansvar er delt mellom separate deler.
- **Mock:** en kontrollert erstatning for en avhengighet i en test.
- **Repository:** en klasse eller et interface som skjuler hvordan data hentes og lagres.

## Typiske feil i et lagdelt oppsett

- Controlleren gjør databasearbeid direkte.
- Viewet beregner priser eller håndhever forretningsregler.
- Servicen skriver med `Console.WriteLine`.
- Alle klasser oppretter avhengighetene sine selv, slik at de blir vanskelige å teste.
- Lagene blandes i én stor `Main`-metode.
