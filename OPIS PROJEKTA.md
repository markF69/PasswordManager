**OPIS PROJEKTA**

**Razvoj MVVM WPF aplikacije uz upotrebu Entity Framework Core i UML modelovanja**

**Tehnologije i alati**

| Kategorija | Tehnologija / Alat |
| :---- | :---- |
| UI | WPF (.NET 6+), XAML |
| Arhitektura | MVVM (Model-View-ViewModel) |
| ORM | Entity Framework Core |
| Baza podataka | SQLite ili SQL Server Express |
| Verzije i timski rad | Git, GitHub (obavezan repozitorijum) |
| Testiranje | NUnit ili xUnit (jedinični testovi) |
| Serijalizacija | JSON (System.Text.Json), XML (XmlSerializer) |
| Dokumentacija | PlantUML, StarUML, draw.io ili slično |
| CI/CD (bonus) | GitHub Actions (za build/test) |

**Zahtevi i obim projekta**

**Funkcionalni zahtevi**

Student osmišljava aplikaciju po sopstvenoj temi, ali mora da uključi:

* **Minimum 6 use case-ova**, npr.:  
  * Kreiranje entiteta (npr. novi korisnik, novi događaj)  
  * Izmena i brisanje postojećih podataka  
  * Pregled i filtriranje podataka (pretraga, sortiranje)  
  * Serijalizacija i učitavanje podataka (JSON/XML)  
  * Autentifikacija (login forma)  
  * Izveštaji / eksport podataka  
  * Rad sa vezanim entitetima (npr. korisnik – narudžbine)  
  * Statistički prikaz ili vizualizacija (opciono)

**Projektne faze i obavezni artefakti**

**1\. Analiza**

* Use Case dijagram sa najmanje 6 funkcionalnosti  
* Kratak opis svakog use case-a (šta korisnik radi)  
* Lista korisničkih uloga (ako ih ima)

**2\. Modelovanje**

* Use case dijagram   
* Dijagram klasa (min. 7 klasa, uključujući bar 1 apstraktnu klasu i bar 1 interfejs)  
  * Nasleđivanje, kompozicija, agregacija  
* Dijagram paketa (organizacija u module/namespaces)  
* Dijagram sekvenci za minimum 2 slučaja upotrebe

**3\. Implementacija**

* MVVM struktura (Model, ViewModel, View)  
  * ViewModel: logika i binding (ICommand, INotifyPropertyChanged)  
  * View: XAML, Code-behind ne sme sadržati poslovnu logiku ni pristup bazi. Dozvoljen je kod koji se odnosi isključivo na ponašanje prikaza, poput upravljanja fokusom ili animacijama.  
* Entity Framework:  
  * Minimum 3 entiteta, povezani relacijama   
    * najmanje jednu relaciju jedan-prema-više;  
    * kreiranje i promenu strukture baze putem EF Core migracija;  
    * validaciju obaveznih polja i relevantnih poslovnih pravila;  
    * definisano ponašanje pri brisanju povezanih podataka;  
    * prikaz razumljive poruke u slučaju greške.  
  * CRUD operacije (kreiranje, čitanje, izmena, brisanje)  
* Serijalizacija u JSON/XML  
* Izveštaj u pdf  
* Desktop forma sa tabelarnim prikazom, detaljima, dijalozima  
* Implementacija **najmanje 2 dizajn šablona**  
  * Jedan šablon treba biti iz grupe **Kreacioni šabloni** (npr. Singleton, Factory, Builder)  
  * Drugi šablon treba biti iz grupe **Strukturni ili ponašajni** (npr. Adapter, Observer, Strategy, Command)

**4\. Testiranje**

* Bar 3 jedinična testa za logiku u ViewModelu  
* (Opciono) testovi za servisne slojeve ili modele

**5\. Git obaveze**

* Minimum 10–15 smislenih commit-ova kroz razvoj  
* Bar jedna grana pored main (npr. feature/serijalizacija) i jedan pull request za njeno spajanje u glavnu granu  
* README fajl sa opisom projekta

 **6\. Dokumentacija**

* PDF dokument sa sledećim:  
  * Use case dijagram \+ opis  
  * Dijagram klasa i sekvenci  
  * Dijagram paketa  
  * Screenshot aplikacije u radu  
  * Arhitektura projekta (folder struktura \+ kratak opis MVVM slojeva)  
  * Opisati gde su primenjeni dizajn šabloni

**7\. Bonus** 

* GitHub Actions za build i testove  
* Deployment kao .exe installer ili ZIP

Student predaje:

* GitHub link projekta  
* PDF dokumentaciju  
* Kratki video (1–3 min) sa demonstracijom funkcionalnosti – preporuka na Youtube sa pravom pristupa UNLISTED