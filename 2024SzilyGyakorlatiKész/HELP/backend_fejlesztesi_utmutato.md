# Backend Fejlesztési Útmutató (ASP.NET Core Web API)

Ez a dokumentum összefoglalja az `1_feladat_backend` projekt logikáját, a felhasznált technológiákat (NuGet csomagokat) és a fejlesztés lépéseit.

## 1. Általános Architektúra és Logika (N-rétegű modell)

Az alkalmazás szétválasztja a különböző felelősségi köröket (Separation of Concerns), így a kód átláthatóbb és könnyebben tesztelhető marad.

### Mappák és Rétegek
*   **Entities (Adatbázis modellek):** Adatbázis táblák leképezései (pl. `Game`). Minden tulajdonság egy-egy oszlop.
*   **Data (Adatelérési réteg):** 
    *   `AppDbContext`: Az EF Core "lelke", kapcsolat a C# kód és a MySQL között.
    *   `GameRepository`: A konkrét adatbázis-műveletekért (olvasás, írás) felelős osztály.
*   **Interfaces (Szerződések):** Definiálják az elvárt metódusokat (pl. `IGameRepository`, `IGameService`), ami elengedhetetlen a lazán csatolt, függőséginjektált kódhoz (Dependency Injection).
*   **Services (Üzleti logika):** Ide kerül minden logika, ami nem pusztán olvasás/írás. Ezen felül ez a réteg felel az Entity-k DTO-vá való átalakításáért is.
*   **DTOs (Data Transfer Objects):** Azok az osztályok, amiket a kliensnek (pl. Angular) kiküldünk. Biztonsági vagy sávszélességi okokból nem a teljes adatbázis objektumot adjuk vissza.
*   **Helpers:** Segédosztályok, mint például az `AutoMapperProfiles`, ami automatizálja a Model -> DTO konverziót.
*   **Controllers (Végpontok):** A külvilág (API) és a belső rendszer közti híd. Fogadja a HTTP kérést, hívja a Service-t, és visszaküldi a megfelelő HTTP státuszkóddal ellátott választ.

### Egy kérés adatáramlása (Életciklus)
1. HTTP Kérés beérkezik -> **Controller**.
2. Controller hívja a **Service**-t.
3. Service hívja a **Repository**-t.
4. Repository lekérdezi az **AppDbContext**-en keresztül az adatbázist.
5. Entity-k (modellek) érkeznek vissza a Service-hez.
6. Service átalakítja (AutoMapper) az Entity-ket **DTO**-vá.
7. DTO-k visszatérnek a Controllerhez.
8. Controller HTTP 200 OK kíséretében JSON formában válaszol a kliensnek.

---

## 2. Szükséges Függőségek (NuGet Csomagok)

A projekthez az alábbi NuGet csomagok telepítése szükséges (verziók a jelenlegi .NET 8.0-ás projekthez igazítva).

### Adatbázis és ORM (Entity Framework Core)
*   **`Pomelo.EntityFrameworkCore.MySql` (v8.0.2):** Lehetővé teszi, hogy az EF Core MySQL (vagy MariaDB) adatbázissal kommunikáljon.
*   **`Microsoft.EntityFrameworkCore.Design` (v8.0.0):** Fejlesztési időben szükséges eszközöket ad, alapfeltétele a migrációk létrehozásának.
*   **`Microsoft.EntityFrameworkCore.Tools` (v8.0.0):** Biztosítja az `Add-Migration` és `Update-Database` parancsokat a konzolban.

### Adatátalakítás (Mapping)
*   **`AutoMapper` (v16.1.1):** Megszünteti a manuális másolgatást (mapping) az adatbázis entitások és a DTO-k között.

### API Dokumentáció és Tesztelés
*   **`Swashbuckle.AspNetCore` (v6.4.0):** Automatikusan legenerálja a Swagger grafikus felületét, ahol a végpontokat (végpontok dokumentációját) lehet böngészőből tesztelni.

---

## 3. Lépésről Lépésre: Új Web API Létrehozása

Ha egy új, hasonló projektet indítasz, az alábbi folyamatot érdemes követni:

1.  **Projekt inicializálása:** Hozd létre az API projektet (`dotnet new webapi`).
2.  **Csomagok telepítése:** Add hozzá a fenti NuGet csomagokat (EF Core, Pomelo, AutoMapper, Swagger).
3.  **Adatbázis konfiguráció:** Írd be a kapcsolatot (Connection string) az `appsettings.json`-be.
4.  **Entitások (Entities) létrehozása:** Írd meg az adatbázis sémáját leképező osztályokat.
5.  **DbContext beállítása:** Hozd létre az `AppDbContext`-et, és regisztráld a `Program.cs`-ben a kapcsolati sztringgel.
6.  **Migrációk futtatása:** `Add-Migration InitialCreate`, majd `Update-Database`.
7.  **Repository réteg:** Készítsd el az Interface-t és a Repository osztályt, majd regisztráld a DI konténerben (`Program.cs`).
8.  **DTO-k és AutoMapper:** Készítsd el a DTO-kat és állítsd be az AutoMapper profilokat. Regisztráld az AutoMappert a `Program.cs`-ben.
9.  **Service réteg:** Hozd létre a Service interface-eket és osztályokat. (Injektáld a repo-t és az automappert). Regisztráld a DI-ben.
10. **Végpontok (Controllers):** Írd meg a Controllereket a megfelelő HTTP metódusokkal (`[HttpGet]`, `[HttpPost]`, stb.).
11. **CORS beállítása:** Ne felejtsd el engedélyezni a `Program.cs`-ben a frontend címét, hogy meg lehessen hívni az API-t külső alkalmazásból.