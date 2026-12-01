# Akaryakıt & Market (Fuel & Dry) Birleşik Kasa Platformu

İstasyon ön saha pompa satışları (**Fuel**) ile market satışlarını (**Dry**) tek satış fişinde birleştiren, kural tabanlı çapraz promosyon motoru ve olay güdümlü anlık vardiya mutabakatı sunan kurumsal modüler yazılım çözümü.

**Teknoloji Yığını:** `.NET 11.0` • `ABP Framework 11.0` • `Modular DDD` • `EF Core (SQL Server 2022)` • `ASP.NET Core MVC (Razor Pages)` • `OpenIddict` • `Docker Compose` • `GitHub Actions`

---

## 1. Sistem Mimarisi

Uygulama, **modüler monolit** mimaride çalışır: tek bir `POC2026` ASP.NET Core Host süreci içerisinde `BBAY` DDD modülünü (`modules/bbay/src/*`) barındırır; `ReplaceDbContext<IBBAYDbContext>` ile modül ve host tablolarını tek bir `POC2026DbContext` ve tek bir **SQL Server 2022** veritabanında birleştirir.

![Sistem Mimarisi](docs/system-architecture.svg)

---

## 2. Domain-Driven Design (DDD) Modeli

İş mantığı anemic servisler yerine **Rich Domain Model** ilkeleriyle `BBAY.Domain` içinde kapsüllenmiştir. Aşağıdaki diyagram tüm Aggregate sınırlarını, alt entity'leri, `ValueObject` gömme stratejisini, `DomainService` koordinasyonunu ve `ILocalEventBus` akışını gösterir:

![BBAY DDD Modeli](docs/domain-aggregates-and-behaviors.svg)

### Temel Tasarım Kararları

- **Value Object (`Money`):** 2 hane yuvarlama (`AwayFromZero`), negatif tutar engeli (`BBAY:NegativeMoneyAmount`) ve para birimi kontrolünü (`BBAY:CurrencyMismatch`) taşır; EF Core `OwnsOne` ile ekstra tablo açılmadan sahip tablolara gömülür.
- **Aggregate Kapsülleme (`Sale`):** `_fuelLines` ve `_dryLines` koleksiyonlarını `IReadOnlyCollection` ile dış müdahaleye kapatır; satır ekleme, indirim uygulama ve fiş kapatma (`Complete`) yalnızca iş kurallarını koruyan domain metotları üzerinden yapılır.
- **Gevşek Bağlılık (`Guid?` & `DomainService`):** `Sale`, `CrossCampaignRule` aggregate'ine yalnızca `AppliedCampaignRuleId` (`Guid?`) ile referans verir; çapraz indirim değerlendirmesini `CampaignManager` (`DomainService`) yürütür.
- **Ayrışık Vardiya Mutabakatı (`ILocalEventHandler`):** `Sale.Complete()` çağrıldığında `SaleCompletedEvent` fırlatılır; `SaleCompletedShiftSummaryHandler` aynı veritabanı işlemi (*Unit of Work*) içinde `DailyShiftSummary` özetini günceller.
- **Aggregate-Only Repositories:** `BBAYEntityFrameworkCoreModule` (`includeAllEntities: false`) yalnızca Aggregate Root'lar (`Sale`, `CrossCampaignRule`, `DailyShiftSummary`) için repository sağlar.

---

## 3. Uçtan Uca Karma Satış İşlem Akışı

Aşağıdaki akış; sepete yakıt ve market ürünü eklenmesinden kampanya önizlemesine, satışın kapatılmasına ve `ILocalEventBus` üzerinden vardiya mutabakatının güncellenmesine kadar hangi alt bağlamın (*Bounded Sub-Context*) hangi adımda çalıştığını gösterir:

![Uçtan Uca Satış Akışı](docs/sale-lifecycle-flow.svg)

---

## 4. Çözüm Yapısı

```text
POC2026/
├── .github/workflows/ci.yml        # Derleme, test ve Docker smoke test pipeline'ı
├── Dockerfile                      # node:20-slim + sdk:11.0 -> aspnet:11.0 multi-stage
├── docker-compose.yml              # sql-server + db-migrator + poc2026-web
├── docs/                           # Mimari diyagramlar ve teknik inceleme kılavuzları
├── POC2026/                        # Host uygulama (OpenIddict, EF Migrations, --migrate-database)
├── POC2026.Tests/                  # Host uçtan uca entegrasyon testleri (TestServer + SQLite)
└── modules/bbay/                   # Fuel & Dry DDD Modülü
    ├── src/
    │   ├── BBAY.Domain.Shared/     # Enum'lar, sabitler, hata kodları, tr/en lokalizasyon
    │   ├── BBAY.Domain/            # Aggregates, Entities, Money VO, CampaignManager, Events, Seed
    │   ├── BBAY.Application.Contracts/ # BBAYPermissions, DTO'lar, AppService sözleşmeleri
    │   ├── BBAY.Application/       # SaleAppService, CampaignAppService
    │   ├── BBAY.EntityFrameworkCore/ # IBBAYDbContext, OwnsOne & backing-field yapılandırması
    │   ├── BBAY.HttpApi/ & Client/ # HTTP API katmanı ve istemci proxy'leri
    │   └── BBAY.Web/               # /BBAY ve /BBAY/Campaigns MVC arayüzleri
    └── test/                       # BBAY.Domain.Tests, BBAY.EntityFrameworkCore.Tests
```

---

## 5. Hızlı Başlangıç

### Docker Compose (Önerilen)

```bash
cp .env.example .env
docker compose up --build -d
```

| Uç Nokta | Adres | Açıklama |
|---|---|---|
| **Birleşik Kasa (POS)** | `http://localhost:8080/BBAY` | Yakıt + market sepeti, kampanya önizleme, fiş kesme ve vardiya özeti |
| **Kampanya Kuralları** | `http://localhost:8080/BBAY/Campaigns` | Çapraz kampanya kuralları yönetimi (`BBAY.Campaigns.*`) |
| **Swagger API** | `http://localhost:8080/swagger` | Otomatik üretilen `/api/app/sale` ve `/api/app/campaign` uç noktaları |
| **Health Check** | `http://localhost:8080/health-status` | Uygulama ve SQL Server veritabanı sağlık durumu |

- **Varsayılan Test Yönetici Hesabı:** `admin` / `Password1`
- Durdurmak için: `docker compose down`

### Yerel .NET 11 SDK

```bash
cd POC2026 && abp install-libs && cd ..
dotnet run --project POC2026/POC2026.csproj -- --migrate-database
dotnet run --project POC2026/POC2026.csproj
```

---

## 6. Testler, CI/CD ve İlgili Dokümanlar

- **Tüm Testleri Çalıştırma:**
  ```bash
  dotnet test POC2026.slnx -c Release
  ```
- **CI/CD Pipeline ([`.github/workflows/ci.yml`](.github/workflows/ci.yml)):** `build-and-test` (`abp install-libs`, `openiddict.pfx`, derleme, testler) ve `docker-package-and-smoke` (`sql-server` + `db-migrator` + `poc2026-web` canlı uç nokta doğrulaması).
- **Ek Teknik Rehberler:** [`docs/architecture-and-cicd.md`](docs/architecture-and-cicd.md) • [`docs/team-evaluation.md`](docs/team-evaluation.md)
