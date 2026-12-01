# Akaryakıt & Market (Fuel & Dry) Birleşik Kasa ve Çapraz Kampanya Platformu

İstasyon perakendeciliğinde ön saha pompa satışları (**Forecourt / Fuel**) ile market ürün satışlarını (**C-Store / Dry**) tek satış fişi sınırında birleştiren, kural tabanlı çapraz promosyon motoru ve olay güdümlü (*Event-Driven*) anlık vardiya mutabakatı sunan kurumsal modüler yazılım çözümü.

Çözüm, **ABP Framework 11.0 (.NET 11.0)** ve **Domain-Driven Design (DDD)** katmanlı modül mimarisi ([`modules/bbay`](modules/bbay)) üzerine inşa edilmiş olup, konteynerize çalışma ortamı ve otomatik CI/CD doğrulama hattı ile uçtan uca standartlaştırılmıştır.

---

## Sistem Mimarisi ve Alt Bağlam (Bounded Sub-Context) Topolojisi

Platform, modüler monolit içinde kendi veri sahipliğine ve sınırlarına sahip **4 ayrışık alt bağlam** olarak tasarlanmıştır; senkron istekler **Web Host / Auto API Gateway** üzerinden akar, vardiya mutabakatı ise **ABP EventBus** üzerinden gevşek bağlı (*decoupled*) gerçekleşir:

![Sistem Mimarisi, Alt Bağlamlar ve EventBus Topolojisi](docs/system-architecture.svg)

### Alt Bağlamlar Arası Bağımlılık ve İletişim Matrisi

| Alt Bağlam (Sub-Context) | Sorumlu Bileşenler | Veritabanı Tabloları | Diğer Bağlamlarla İlişki Biçimi |
|---|---|---|---|
| **Mixed POS (Sale Sub-Context)** | `SaleAppService`, `Sale`, `FuelSaleLine`, `DrySaleLine`, `Money` | `BBAYSales`, `BBAYFuelSaleLines`, `BBAYDrySaleLines` | Kampanyalara yalnızca `Guid? AppliedCampaignRuleId` ile referans verir (doğrudan EF Core navigation yok); `Complete()` sonrası `SaleCompletedEvent` yayınlar. |
| **Cross-Promotion (Campaign Sub-Context)** | `CampaignAppService`, `CrossCampaignRule`, `CampaignManager` | `BBAYCrossCampaignRules` | `CampaignManager` (`DomainService`), `Sale` ve `CrossCampaignRule` aggregate'lerini koordine ederek indirim tutarını hesaplar ve `Sale` üzerine uygular. |
| **Shift Reconciliation Sub-Context** | `SaleCompletedShiftSummaryHandler`, `DailyShiftSummary` | `BBAYDailyShiftSummaries` | `Sale`'i doğrudan çağırmaz; `ILocalEventHandler<SaleCompletedEvent>` üzerinden aynı Unit of Work içinde vardiya özetini günceller. |
| **Identity & Permission Context** | `OpenIddict`, `ABP Identity`, `BBAYPermissions` | `AbpUsers`, `AbpPermissions`, `OpenIddict*` | `SaleAppService` ve `CampaignAppService` uç noktalarını `BBAY.Sales.*` ve `BBAY.Campaigns.*` yetki politikalarıyla korur. |

---

## Domain Modeli: Aggregate Sınırları, Value Object'ler ve Davranışlar

Domain katmanı anemic setter'lar yerine **Rich Domain Model** yaklaşımıyla tasarlanmıştır; her iş kuralı ilgili entity veya değer nesnesi içinde korunur:

![BBAY Domain Modeli: Aggregate Sınırları, Value Object'ler ve Davranışlar](docs/domain-aggregates-and-behaviors.svg)

### Domain Nesneleri ve Davranış Kataloğu

| Bileşen | DDD Rolü & Kalıcılık | Bağımlılık & İlişki | Temel Davranış Metotları ve İş Kuralları (`BusinessException`) |
|---|---|---|---|
| **`Money`** | `ValueObject` (`OwnsOne` ile sahip tabloya gömülür; ayrı tablo açmaz) | `Sale`, `FuelSaleLine`, `DrySaleLine`, `CrossCampaignRule`, `DailyShiftSummary` içinde değer kopyası (`.Copy()`) | `Add()`, `Subtract()`, `Multiply()`, `ApplyPercentage()`, `Zero()`, `Copy()` — 2 hane yuvarlama (`AwayFromZero`), negatif tutar engeli (`BBAY:NegativeMoneyAmount`), para birimi kontrolü (`BBAY:CurrencyMismatch`). |
| **`Sale`** | `FullAuditedAggregateRoot<Guid>` (`BBAYSales`) | `_fuelLines` ve `_dryLines` koleksiyonlarını kapsüller (`IReadOnlyCollection`); `CrossCampaignRule`'a yalnızca `Guid?` ile bağlanır | `AddFuelLine()`, `AddDryLine()`, `ApplyCampaignDiscounts()`, `RecalculateTotals()`, `Complete()` — boş fiş kapatmayı (`BBAY:EmptySaleCannotBeCompleted`) ve tamamlanmış fişte değişikliği (`BBAY:SaleAlreadyCompleted`) engeller; `SaleCompletedEvent` üretir. |
| **`FuelSaleLine`** | Alt `Entity<Guid>` (`BBAYFuelSaleLines`, Cascade) | Yalnızca `Sale` aggregate root'u üzerinden oluşturulur (ayrı repository yok) | Kurucu doğrulamaları: `PumpNumber <= 0` (`BBAY:InvalidPumpNumber`), `Liters <= 0` (`BBAY:InvalidFuelLiters`); satır toplamını (`UnitPrice * Liters`) hesaplar. |
| **`DrySaleLine`** | Alt `Entity<Guid>` (`BBAYDrySaleLines`, Cascade) | Yalnızca `Sale` aggregate root'u üzerinden yönetilir | `ApplyDiscount(Money)`, `ClearDiscount()` — `Quantity <= 0` (`BBAY:InvalidDryQuantity`); brüt tutarı aşan indirimleri güvenli sınırda tutar. |
| **`CrossCampaignRule`** | `FullAuditedAggregateRoot<Guid>` (`BBAYCrossCampaignRules`) | `MinimumFuelAmount` (`Money`) değer nesnesine sahiptir; diğer aggregate'lere bağımlılığı yoktur | `EnsureUsableAt(now)`, `IsUsableAt(now)`, `SetActive(bool)` — pasif (`BBAY:CampaignInactive`), süresi dolmuş (`BBAY:CampaignExpired`), başlamamış (`BBAY:CampaignNotYetStarted`), geçersiz oran/tarih aralığı kontrolleri. |
| **`CampaignManager`** | `DomainService` | İki ayrı Aggregate Root'u (`Sale` & `CrossCampaignRule`) koordine eder | `ApplyCampaign(sale, rule, now)` ve `FindBestMatchingActiveRule(sale, rules, now)` — yakıt eşiği kontrolü, en yüksek indirimi sağlayan aktif kural seçimi. |
| **`DailyShiftSummary`** | `FullAuditedAggregateRoot<Guid>` (`BBAYDailyShiftSummaries`) | `SaleCompletedShiftSummaryHandler` (`ILocalEventHandler`) tarafından güncellenir | `RegisterSale(liters, fuelGross, dryGross, discount, net)` — gün bazlı tekil (`ShiftDate` unique index) fiş sayısı, litre ve finansal toplamları biriktirir. |

---

## DDD Katman Bağımlılıkları ve Çalışma Akışı

### Katman Bağımlılık Mimarisi (`modules/bbay` & `POC2026`)

Modül katmanları dıştan içe doğru tek yönlü bağımlılık kuralına uyar; host uygulama (`POC2026`) ise çalışma zamanında `ReplaceDbContext<IBBAYDbContext>` ve Auto API Controller mekanizmalarıyla modülü tek veritabanı ve tek web sürecinde birleştirir:

![BBAY ABP DDD Katman Bağımlılık Diyagramı](docs/ddd-layer-dependencies.svg)

### İstek Yürütme Akışı (Execution Flow)

Kasa arayüzünden (`/BBAY`) veya harici REST istemcilerinden gelen her işlem, cross-cutting güvenlik/yetki/validasyon katmanlarından geçerek atomik Unit of Work içinde sonlanır:

![Karma Satış İsteğinin Katmanlar Boyunca Çalışma Akışı](docs/ddd-execution-flow.svg)

### Çözüm Klasör ve Proje Yapısı

| Katman / Dizin | Sorumluluk |
|---|---|
| `modules/bbay/src/BBAY.Domain.Shared` | Enum'lar (`FuelType`, `DryCategory`, `SaleStatus`), sabitler (`BBAYConsts`), hata kodları (`BBAYErrorCodes`) ve `tr` / `en` kaynakları |
| `modules/bbay/src/BBAY.Domain` | Aggregate Root'lar, Entity'ler, `Money` (`ValueObject`), `CampaignManager`, `SaleCompletedShiftSummaryHandler` ve `BBAYCampaignDataSeedContributor` |
| `modules/bbay/src/BBAY.Application.Contracts` | `BBAYPermissions`, DTO sözleşmeleri ve `ISaleAppService` / `ICampaignAppService` arayüzleri |
| `modules/bbay/src/BBAY.Application` | İş akışı orkestrasyonu (`SaleAppService`, `CampaignAppService`), önizleme hesaplama ve yetki denetimleri |
| `modules/bbay/src/BBAY.EntityFrameworkCore` | `IBBAYDbContext`, `OwnsOne` ve backing-field koleksiyon yapılandırması |
| `modules/bbay/src/BBAY.HttpApi` & `HttpApi.Client` | Modül HTTP API entegrasyonu ve istemci proxy altyapısı |
| `modules/bbay/src/BBAY.Web` | Birleşik Kasa Konsolu (`/BBAY`) ve Çapraz Kampanya Kuralları (`/BBAY/Campaigns`) Razor Pages arayüzleri |
| `POC2026/` | Ana ASP.NET Core MVC Host, OpenIddict kimlik doğrulama, EF Core SQL Server migration'ları, `--migrate-database` yürütücüsü ve sağlık kontrolleri |
| `modules/bbay/test/*` & `POC2026.Tests/` | Domain birim testleri, SQLite In-Memory EF Core testleri ve Host uçtan uca entegrasyon testleri |

---

## Uygulama Modülleri ve Servis Uç Noktaları

| Modül / Uç Nokta | Açıklama |
|---|---|
| `/BBAY` | Birleşik Kasa (Fuel & Dry POS), sepet önizleme, kampanya seçimi, fiş kesme ve canlı Vardiya Özeti |
| `/BBAY/Campaigns` | Çapraz kampanya kurallarını listeleme, aktif/pasif yönetimi ve yeni kampanya tanımlama |
| `/swagger` | Otomatik üretilen REST API dokümantasyonu (`/api/app/sale`, `/api/app/campaign`) |
| `/health-status` | Uygulama ve SQL Server veritabanı bağlantı sağlığı JSON uç noktası |

---

## Çalıştırma ve Dağıtım

### 1. Docker Compose ile Kurulum (Önerilen)

Tek komutla **SQL Server 2022**, otomatik şema/seed çalıştırıcısı (`db-migrator`) ve **Web uygulaması** (`http://localhost:8080`) ayağa kalkar:

```bash
cp .env.example .env
docker compose up --build -d
```

Durdurmak için:

```bash
docker compose down
```

- **Web Konsolu:** `http://localhost:8080`
- **Birleşik Kasa:** `http://localhost:8080/BBAY`
- **Kampanya Kuralları:** `http://localhost:8080/BBAY/Campaigns`
- **Swagger API:** `http://localhost:8080/swagger`
- **Varsayılan Test Yönetici Hesabı:** `admin` / `Password1`

### 2. Yerel .NET 11 SDK ile Çalıştırma

1. İstemci kütüphanelerini (`POC2026/wwwroot/libs`) indirin:
   ```bash
   cd POC2026 && abp install-libs
   ```
2. Veritabanı migration ve başlangıç kampanya verilerini uygulayın (`POC2026/appsettings.json`):
   ```bash
   dotnet run --project POC2026/POC2026.csproj -- --migrate-database
   ```
3. Testleri çalıştırın ve uygulamayı başlatın:
   ```bash
   dotnet test POC2026.slnx -c Release
   dotnet run --project POC2026/POC2026.csproj
   ```

---

## İş Kuralları ve Operasyonel Doğrulama Senaryoları

Başlangıç tohumlama (`BBAYCampaignDataSeedContributor`) çalıştırıldığında 2 aktif ve 1 tarihi geçmiş örnek kural otomatik oluşturulur:

| Senaryo | Girdi | Beklenen Sonuç |
|---|---|---|
| **Eşik Üstü Çapraz İndirim** | `1.200 TRY` Kurşunsuz 95 (30L × 40 TRY) + `2 × 80 TRY` Filtre Kahve | `1.000 TL Yakıta Kahvede %50 İndirim` uygulanır (`80 TRY` indirim, `1.280 TRY` net, Vardiya Özeti güncellenir). |
| **Eşik Altı Standart Satış** | `600 TRY` Motorin (15L × 40 TRY) + `2 × 80 TRY` Filtre Kahve | Minimum yakıt eşiği sağlanmadığı için indirim `0 TRY` hesaplanır (`760 TRY` net). |
| **Domain Validasyon Koruması** | `0` litre yakıt satırı, boş sepet veya süresi dolmuş kampanya seçimi | Sırasıyla `BBAY:InvalidFuelLiters`, `BBAY:EmptySaleCannotBeCompleted` veya `BBAY:CampaignExpired` lokalize iş kuralı hatası döner. |

---

## Otomatik Testler ve CI/CD Pipeline Yapısı

[`.github/workflows/ci.yml`](.github/workflows/ci.yml) iki aşamalı standart kalite kapısı sunar:

1. **`build-and-test`:** `.NET 11` SDK ve Node.js 20 kurulumu, `abp install-libs` ile istemci varlıklarının hazırlanması, `openiddict.pfx` sertifika üretimi, `Release` derleme ve `POC2026.slnx` altındaki tüm test projelerinin (`BBAY.Domain.Tests`, `BBAY.EntityFrameworkCore.Tests`, `POC2026.Tests`) koşumu.
2. **`docker-package-and-smoke`:** Multi-stage [`Dockerfile`](Dockerfile) ile üretim imajının oluşturulması, `docker compose` üzerinde SQL Server 2022 + `db-migrator` + Web servisinin ayağa kaldırılması, `/health-status`, `/swagger/v1/swagger.json` ve `/BBAY` uç noktalarının doğrulanması; `main` dalı ve `v*` etiketlerinde GHCR imaj yayını.

---

## İlgili Teknik Dokümanlar ve Sorun Giderme

- **Mimari Kararlar ve CI/CD Standartları:** [`docs/architecture-and-cicd.md`](docs/architecture-and-cicd.md)
- **Fonksiyonel Kabul Senaryoları ve İnceleme Kılavuzu:** [`docs/team-evaluation.md`](docs/team-evaluation.md)

### Sık Karşılaşılan Durumlar

- **HTTP Container Ortamında Oturum Açma:** TLS termination olmadan yerel container çalıştırılırken `AuthServer__RequireHttpsMetadata=false`, `App__SelfUrl` ve `AuthServer__Authority` değerleri aynı HTTP origin'e ayarlanmalıdır.
- **İstemci Kütüphaneleri Eksik (`wwwroot/libs`):** `POC2026` dizininde `abp install-libs` çalıştırılmalıdır (Docker build bunu otomatik yürütür).
- **`openiddict.pfx` Bulunamadı:** `dotnet dev-certs https -ep POC2026/openiddict.pfx -p 57f95206-f2c6-48e3-99c6-5d39c1d03214` komutuyla imzalama sertifikası üretilmelidir.
- **SQL Server Bağlantı Zaman Aşımı:** `docker compose ps` çıktısında `poc2026-sqlserver` servisinin `healthy` durumunda ve `MSSQL_SA_PASSWORD` değerinin karmaşıklık politikasına uygun olduğundan emin olunmalıdır.
