# VVS-DevOps-AI

Integracija automatskih testova u DevOps (CI/CD) pipeline i AI analiza padova testova.

## Sistem pod testom

Jednostavan REST API za upravljanje zadacima, izrađen u C# i ASP.NET Core (.NET 8).
Podaci se čuvaju u memoriji. Nakon ponovnog pokretanja aplikacije lista je prazna i ID ponovo počinje od 1.

## Pokretanje

Potreban je .NET 8 SDK i, za rad kroz Visual Studio, workload ASP.NET and web development. Za prvo preuzimanje NuGet paketa potreban je internet.

1. Otvoriti `VVS-DevOps-AI.sln` u Visual Studiju.
2. Odabrati `TaskApi` kao Startup Project.
3. Pokrenuti F5 ili Ctrl+F5. Preglednik otvara http://localhost:5050/api/tasks.
4. Test > Test Explorer > Run All Tests.

Alternativno, iz korijena repozitorija:

```bash
dotnet restore VVS-DevOps-AI.sln
dotnet build VVS-DevOps-AI.sln
dotnet test VVS-DevOps-AI.sln
dotnet run --project TaskApi
```

Datoteka `TaskApi/TaskApi.http` sadrži primjere HTTP zahtjeva za ručnu demonstraciju (POST prije PUT/DELETE, uz stvarni ID iz POST odgovora). To nisu automatski API testovi.

## Specifikacija API-ja

| Metoda | Putanja | Uspjeh | Greška |
| --- | --- | --- | --- |
| GET | /api/tasks | 200, JSON niz zadataka | |
| POST | /api/tasks | 201, kreirani zadatak | 400, nevalidan zahtjev |
| PUT | /api/tasks/{id} | 200, ažurirani zadatak | 400, nevalidan naslov; 404, nepostojeći ID uz validan zahtjev |
| DELETE | /api/tasks/{id} | 204, bez tijela odgovora | 404, nepostojeći ID |

JSON za POST i PUT:

```json
{
  "title": "Uciti VVS",
  "isCompleted": false
}
```

- `title` je obavezan neprazan string. Samo razmaci, null ili izostavljen naslov nisu dozvoljeni. Rubni razmaci uklanjaju se pri čuvanju.
- `isCompleted` je boolean. Ako je izostavljen, podrazumijevana vrijednost je false (i pri PUT-u).
- PUT zamjenjuje naziv i status postojećeg zadatka. ID iz putanje se ne mijenja.
- ID dodjeljuje server. ID se ne koristi ponovo nakon brisanja dok aplikacija radi.
- Pogrešno formatiran JSON ili nekompatibilni tipovi podataka dovode do HTTP 400 uz odgovarajući Content-Type application/json.
- Nevalidan naslov provjerava se prije provjere postoji li ID pri PUT-u.
- Primjer odgovora: `{"id":1,"title":"Uciti VVS","isCompleted":false}`.
- GET vraća sve zadatke; za nepostojeći pojedinačni ID nema GET endpointa (u postavci zadatka dovoljna su četiri endpointa).

## Unit testiranje

| Test | Očekivani rezultat |
|---|---|
| Add_ValidTitle_AddsTaskToList | Zadatak se čuva s ID-em, očišćenim naslovom i početnim statusom false. |
| Add_WhitespaceTitle_ThrowsArgumentException | Izuzetak; lista ostaje prazna. |
| Update_ExistingTask_ChangesTitleAndStatus | Naziv i status ažurirani; ID ostaje isti. |
| Update_UnknownId_ReturnsNull | Vraća null; lista ostaje prazna. |
| Delete_ExistingTask_RemovesTaskFromList | Vraća true; zadatak uklonjen iz liste. |

Svaki unit test kreira vlastiti TodoService, bez pokretanja web servera ili zavisnosti od drugih testova. Koristi se Arrange–Act–Assert pristup.

## Nastavak timskog rada

- Osoba 2: dodaje zaseban projekat za automatske API/integracijske testove i koristi ovu specifikaciju. Klasa Program je public partial radi lakšeg korištenja WebApplicationFactory; svaki test treba izolovati svoje stanje.
- Osoba 3: dodaje GitHub Actions workflow i Branch Protection. Solution se može koristiti za build i pokretanje svih testova; kada osoba 2 doda projekat, treba ga uključiti u solution.
- Osoba 4: izvodi tri odvojena eksperimenta kroz CI i analizira sirove logove.

Ovaj početni kod ne sadrži automatske API testove, CI konfiguraciju ni eksperimente.
