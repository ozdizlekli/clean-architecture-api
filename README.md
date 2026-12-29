# Clean Architecture API

![.NET](https://img.shields.io/badge/.NET-7.0-512BD4?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-2022-CC2927?logo=microsoftsqlserver&logoColor=white)
![EF Core](https://img.shields.io/badge/EF%20Core-7.0-512BD4)
![JWT](https://img.shields.io/badge/Auth-JWT-000000?logo=jsonwebtokens&logoColor=white)

.NET 7 ile **Clean Architecture** katmanlı yapısı, **CQRS (MediatR)**, **JWT + refresh token** ve **rol tabanlı yetkilendirme** öğrenmek için geliştirdiğim bir Web API projesi.

> Bu bir öğrenme projesidir; üretim ortamı için hazırlanmış bir ürün değildir. Bilinen sınırlar aşağıda açıkça listelenmiştir.

## Mimari

```mermaid
flowchart LR
    WebApi[WebApi<br/>Program, Middleware, Swagger] --> Presentation[Presentation<br/>Controllers]
    WebApi --> Infrastructure[Infrastructure<br/>JWT, Mail, Role filtresi]
    WebApi --> Persistence[Persistence<br/>EF Core, Identity, Migrations]
    Presentation --> Application
    Infrastructure --> Application
    Persistence --> Application
    Application[Application<br/>CQRS, Validation, Behaviors] --> Domain[Domain<br/>Entities]
```

| Katman | Sorumluluk |
|---|---|
| `Core/Domain` | Varlıklar (Car, AppUser, Role, UserRole, ErrorLog) |
| `Core/Application` | MediatR komutları/sorguları, FluentValidation, AutoMapper, arayüzler |
| `External/Persistence` | EF Core 7 + Identity, `ApplicationDbContext`, migration'lar |
| `External/Infrastructure` | JWT üretimi, `[Role]` yetki filtresi, mail servisi (iskelet) |
| `External/Presentation` | API controller'ları (`api/[controller]/[action]`) |
| `CleanArchitecture.WebApi` | Giriş noktası, DI kurulumları (`IServiceInstaller`), `ExceptionMiddleware`, Swagger |
| `test/CleanArchitecture.UnitTest` | xUnit test projesi |

## Özellikler

- JWT ile giriş (Login) ve **refresh token** ile yeni token alma
- `[Role("...")]` özniteliği ile **rol tabanlı** endpoint yetkilendirme (kullanıcıya atanmış rollere bakar)
- CQRS: komut/sorgu ayrımı (MediatR), FluentValidation ile doğrulama
- Sayfalamalı listeleme (`Cars/GetAll`, X.PagedList)
- `ExceptionMiddleware`: hataları veritabanındaki `ErrorLogs` tablosuna yazar
- Swagger arayüzünde Bearer token ile yetkilendirme (**Authorize** düğmesi)

## Çalıştırma

Gereksinimler: .NET 7 SDK (`global.json` 7.0.410'a sabitler), Docker (SQL Server için).

**1) SQL Server'ı başlatın** (şifreyi kendiniz belirleyin; büyük/küçük harf ve rakam içersin):

```bash
docker run --platform linux/amd64 -e ACCEPT_EULA=Y -e MSSQL_SA_PASSWORD='<SIFRENIZ>' \
  -p 1433:1433 --name clean-arch-sql -d mcr.microsoft.com/mssql/server:2022-latest
```

**2) Gizli bilgileri ortam değişkeni olarak verin** (koda/repoya yazılmaz):

```bash
export ConnectionStrings__SqlServer="Server=localhost,1433;Database=CleanArchitectureDb;User Id=SA;Password=<SIFRENIZ>;TrustServerCertificate=True;"
export Jwt__SecretKey="<en az 32 karakterlik rastgele bir metin>"
```

**3) Veritabanını oluşturun ve çalıştırın:**

```bash
dotnet tool restore
dotnet ef database update \
  --project src/External/CleanArchitecture.Persistence \
  --startup-project src/CleanArchitecture.WebApi

dotnet run --project src/CleanArchitecture.WebApi --launch-profile http
```

Swagger: <http://localhost:5253/swagger>

> Migration'lar uygulama açılırken otomatik uygulanmaz; 3. adımdaki `database update` gerekir.
> Docker Compose ile çalıştırma (`cp .env.example .env` → `docker compose up --build`) hazırlandı ancak **henüz test edilmedi**; test ettiğim yol yukarıdaki `dotnet run` yoludur.

## API

Tüm endpoint'ler `POST` ve `api/[controller]/[action]` biçimindedir.

| Endpoint | Yetki | Gövde |
|---|---|---|
| `Auth/Register` | Herkese açık | `email, userName, nameLastName, password` |
| `Auth/Login` | Herkese açık | `userNameOrEmail, password` → `token, refreshToken, refreshTokenExpires, userId` |
| `Auth/CreateTokenByRefreshToken` | Token | `userId, refreshToken` |
| `Roles/Create` | Token | `name` |
| `UserRoles/Create` | Token | `roleId, userId` |
| `Cars/Create` | Token + `Create` rolü | `name, model, enginePower` |
| `Cars/GetAll` | Token + `GetAll` rolü | `pageNumber, pageSize, search` |

Şifre kuralı: büyük harf, küçük harf, rakam ve özel karakter içermeli; kullanıcı adı en az 3 karakter.

## 📸 Çalışırken

Aşağıdaki akış yerelde uçtan uca denenmiştir: kayıt → giriş → rol oluşturma → kullanıcıya rol atama → rol gerektiren endpoint'leri çağırma. (Token'lar görsellerde gizlenmiştir; veriler test amaçlıdır.)

**1) Giriş (JWT + refresh token döner)**
![Login](docs/01-login.png)

**2) Rol oluşturma**
![Roles/Create](docs/02-roles-create.png)

**3) Kullanıcıya rol atama**
![UserRoles/Create](docs/03-userroles-create.png)

**4) `Create` rolü gerektiren endpoint: araç ekleme**
![Cars/Create](docs/04-cars-create.png)

**5) `GetAll` rolü gerektiren endpoint: sayfalı listeleme**
![Cars/GetAll](docs/05-cars-getall.png)

## Yapılandırma

| Değişken | Açıklama |
|---|---|
| `ConnectionStrings__SqlServer` | SQL Server bağlantı cümlesi (zorunlu) |
| `Jwt__SecretKey` | JWT imza anahtarı, en az 32 karakter (zorunlu) |
| `Jwt__Issuer`, `Jwt__Audience` | İsteğe bağlı; varsayılanlar `appsettings.json`'da |

`appsettings.json` içinde şifre veya anahtar **bulunmaz**.

## Bilinen sınırlar

- **Öğrenme projesi:** üretim sertleştirmesi yapılmadı (rate limiting, HTTPS zorunluluğu vb. yok).
- `Roles/Create` Swagger'ın varsayılan gövdesiyle (`"string"`) çağrılırsa `string` adlı bir rol oluşur.
- Doğrulama hataları şu an düzgün HTTP durum kodlarıyla değil, genel hata yanıtıyla dönebilir.
- Migration'lar otomatik uygulanmaz.
- Mail servisi bir iskelettir (SMTP bilgileri boş).
- MediatR 13+ ticari lisans uyarısı verir ("geliştirme ve test için serbest"); ileride 12.x'e düşürmek veya lisans almak gerekir.
- Docker Compose yolu test edilmedi; JWT paketleri (JwtBearer 7.0.5 ile IdentityModel 8.14.0) yerelde çalıştı ama kapsamlı test edilmedi.
- Birim testleri kısıtlıdır (`CarsControllerUnitTest`).

## Neler öğrendim

- Bağımlılıkların yönü: iç katmanlar dışarıyı bilmez (Domain ← Application ← External).
- MediatR ile CQRS ve pipeline davranışları (validation).
- Identity + JWT + refresh token akışı ve `[Role]` ile özel yetki filtresi.
- Gizli bilgilerin koddan ayrılması (ortam değişkenleri) ve `System.IdentityModel` paket sürümü uyuşmazlığının (`TypeInitializationException`) çözümü.
