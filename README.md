# Akaryakıt & Market (Fuel & Dry) Birleşik Kasa Platformu

İstasyon ön saha pompa satışları (**Fuel**) ile market satışlarını (**Dry**) tek satış fişinde birleştiren, kural tabanlı çapraz promosyon motoru ve olay güdümlü anlık vardiya mutabakatı sunan kurumsal modüler yazılım çözümü.

**Teknoloji Yığını:** `.NET 11.0` • `ABP Framework 11.0` • `Modular DDD` • `EF Core (SQL Server 2022)` • `ASP.NET Core MVC (Razor Pages)` • `OpenIddict` • `Docker Compose` • `GitHub Actions`

---

## 1. Kurulum ve Çalıştırma

### Docker Compose ile Ayağa Kaldırma (Önerilen)

Makinenizde yalnızca **Git** ve **Docker Desktop** (veya *Docker Engine + Compose v2*) kurulu olması yeterlidir; `.NET SDK`, `Node.js` veya `SQL Server` kurulumu gerekmez.

```bash
# 1. Repoyu klonlayın ve proje dizinine geçin
git clone https://github.com/bilalbayindirr-beep/POC2026_Final.git
cd POC2026_Final

# 2. Ortam değişkenleri dosyasını oluşturun (Windows CMD için: copy .env.example .env)
cp .env.example .env

# 3. Ortak uygulama imajını (poc2026-app:local) tek seferde derleyin
docker compose build db-migrator

# 4. SQL Server, veritabanı migration/seed ve Web uygulamasını sırasıyla başlatın
docker compose up -d

# 5. Konteynerlerin durumunu doğrulayın (poc2026-web -> healthy olmalı)
docker compose ps
```

> **İlk Açılış Akışı (~20–30 sn):** `sql-server` sağlık kontrolünden (`healthy`) geçtikten sonra `db-migrator` otomatik olarak EF Core şemasını ve başlangıç verilerini yükleyip kapanır (`Exited (0)`), ardından `poc2026-web` yayına alınır.

| Uç Nokta | Adres | Açıklama |
|---|---|---|
| **Birleşik Kasa (POS)** | `http://localhost:8080/BBAY` | Yakıt + market sepeti, kampanya önizleme, fiş kesme ve vardiya özeti |
| **Kampanya Kuralları** | `http://localhost:8080/BBAY/Campaigns` | Çapraz kampanya kuralları yönetimi (`BBAY.Campaigns.*`) |
| **Swagger API** | `http://localhost:8080/swagger` | Otomatik üretilen `/api/app/sale` ve `/api/app/campaign` uç noktaları |
| **Health Check** | `http://localhost:8080/health-status` | Uygulama ve SQL Server veritabanı sağlık durumu |

- **Varsayılan Test Yönetici Hesabı:** `admin` / `Password1`
- **Logları İzleme:** `docker compose logs -f poc2026-web`
- **Durdurma / Sıfırlama:** `docker compose down` *(veritabanı hacmini de silmek için: `docker compose down -v`)*

### Yerel .NET 11 SDK ile Çalıştırma (Alternatif)

```bash
cd POC2026 && abp install-libs && cd ..
dotnet run --project POC2026/POC2026.csproj -- --migrate-database
dotnet run --project POC2026/POC2026.csproj
```

---

## 2. Sistem Mimarisi

Uygulama, **modüler monolit** mimaride çalışır: tek bir `POC2026` ASP.NET Core Host süreci içerisinde `BBAY` DDD modülünü (`modules/bbay/src/*`) barındırır; `ReplaceDbContext<IBBAYDbContext>` ile modül ve host tablolarını tek bir `POC2026DbContext` ve tek bir **SQL Server 2022** veritabanında birleştirir.

![Temel Sistem Mimarisi](docs/architecture.svg)

### Temel Tasarım Notları

- **Value Object (`Money`):** 2 hane yuvarlama (`AwayFromZero`), negatif tutar engeli (`BBAY:NegativeMoneyAmount`) ve para birimi kontrolünü (`BBAY:CurrencyMismatch`) taşır; EF Core `OwnsOne` ile sahip tablolara gömülür.
- **Aggregate Kapsülleme (`Sale`):** `_fuelLines` ve `_dryLines` koleksiyonlarını `IReadOnlyCollection` ile korur; satır ekleme, indirim uygulama ve fiş kapatma (`Complete`) yalnızca domain metotları üzerinden yapılır.
- **Gevşek Bağlılık (`Guid?` & `DomainService`):** `Sale`, `CrossCampaignRule` aggregate'ine yalnızca `AppliedCampaignRuleId` (`Guid?`) ile referans verir; çapraz indirim değerlendirmesini `CampaignManager` yürütür.
- **Ayrışık Vardiya Mutabakatı (`ILocalEventHandler`):** `Sale.Complete()` çağrıldığında `SaleCompletedEvent` fırlatılır; `SaleCompletedShiftSummaryHandler` aynı *Unit of Work* içinde `DailyShiftSummary` özetini günceller.
- **Aggregate-Only Repositories:** `BBAYEntityFrameworkCoreModule` (`includeAllEntities: false`) yalnızca Aggregate Root'lar (`Sale`, `CrossCampaignRule`, `DailyShiftSummary`) için repository sağlar.

---

## 3. Uçtan Uca Satış Akışı

Aşağıdaki 5 adımlı animasyonlu akış; sepete yakıt ve market ürünü eklenmesinden çapraz kampanya indiriminin hesaplanmasına, satışın kapatılıp `ILocalEventBus` üzerinden vardiya mutabakatının güncellenmesine ve her şeyin tek atomik transaction ile SQL Server'a yazılmasına kadar tüm süreci adım adım gösterir:

![Uçtan Uca Satış Akışı](docs/sale-flow.svg)

### Olay Güdümlü Vardiya Mutabakatı (`ILocalEventBus`)

Satış kapatma işlemi ile günlük vardiya mutabakatı (`DailyShiftSummary`) arasındaki bağı gevşek tutmak ve her iki işlemi **tek atomik veritabanı transaction'ı (Unit of Work)** içinde garanti altına almak için ABP'nin `ILocalEventBus` altyapısı kullanılır. Herhangi bir hata durumunda hem `Sale` hem de `DailyShiftSummary` değişiklikleri otomatik olarak geri alınır (*rollback*).

![ILocalEventBus Olay Akışı](docs/eventbus-flow.svg)

> **Etkileşimli Simülatör:** Adım adım oynatma ve hata/rollback simülasyonu için [`docs/eventbus-interactive.html`](docs/eventbus-interactive.html) dosyasını tarayıcınızda açabilirsiniz.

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

## 5. Testler, CI/CD ve İlgili Dokümanlar

- **Tüm Testleri Çalıştırma:**
  ```bash
  dotnet test POC2026.slnx -c Release
  ```
- **CI/CD Pipeline ([`.github/workflows/ci.yml`](.github/workflows/ci.yml)):** `build-and-test` (`abp install-libs`, `openiddict.pfx`, derleme, testler) ve `docker-package-and-smoke` (`sql-server` + `db-migrator` + `poc2026-web` canlı uç nokta doğrulaması).
- **Ek Teknik Rehberler:** [`docs/architecture-and-cicd.md`](docs/architecture-and-cicd.md) • [`docs/team-evaluation.md`](docs/team-evaluation.md)
