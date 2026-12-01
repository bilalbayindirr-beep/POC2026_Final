# Akaryakıt & Market (Fuel & Dry) Domain Mimarisi ve Platform Mühendisliği Standartları

## 1. BBAY Modülü DDD Tasarım Kararları

> İlgili mimari diyagramlar: [Sistem & Alt Bağlam Topolojisi](system-architecture.svg) • [Aggregate & Davranış Haritası](domain-aggregates-and-behaviors.svg) • [DDD Katman Bağımlılıkları](ddd-layer-dependencies.svg) • [İstek Yürütme Akışı](ddd-execution-flow.svg)

### 1.1 Değer Nesnesi & EF Core `OwnsOne` (`Money`)
- `BBAY.Domain/Money.cs`, `Volo.Abp.Domain.Values.ValueObject` sınıfından türer; 2 hane `MidpointRounding.AwayFromZero` yuvarlama, negatif tutar engeli (`BBAY:NegativeMoneyAmount`) ve para birimi uyuşmazlığı kontrolünü (`BBAY:CurrencyMismatch`) kendi içinde kapsüller.
- `BBAYDbContextModelCreatingExtensions.cs` içinde `OwnsOne` kullanılarak ayrı bir tablo açılmadan sahip olan entity tablolarına (`BBAYSales`, `BBAYFuelSaleLines`, `BBAYDrySaleLines`, `BBAYCrossCampaignRules`, `BBAYDailyShiftSummaries`) sütun olarak gömülür.
- EF Core Change Tracker aynı owned-type referansını iki property arasında paylaşmaya izin vermediği için domain içinde tüm atamalar `.Copy()` üzerinden yeni değer kopyası olarak yapılır.

### 1.2 Birleşik Satış Aggregate Sınırı & Kapsülleme (`Sale`, `CrossCampaignRule`, `DailyShiftSummary`)
- `Sale` (`FullAuditedAggregateRoot<Guid>`), pompa (`_fuelLines`) ve market (`_dryLines`) koleksiyonlarını dış müdahaleye kapatıp `IReadOnlyCollection` olarak sunar.
- Satır ekleme (`AddFuelLine`, `AddDryLine`), kampanya indirimi uygulama (`ApplyCampaignDiscounts`) ve fiş kapatma (`Complete`) yalnızca domain metotları üzerinden yapılır. EF Core `PropertyAccessMode.Field` ile doğrudan backing field'lara yazar.
- `BBAYEntityFrameworkCoreModule` içinde `includeAllEntities: false` kullanılarak alt satırlar (`FuelSaleLine`, `DrySaleLine`) için repository üretimi bilinçli olarak engellenmiştir.

### 1.3 Çapraz Promosyon Değerlendirme Servisi (`CampaignManager`)
- `Sale` ve `CrossCampaignRule` olmak üzere iki ayrı Aggregate Root'u ilgilendiren çapraz indirim değerlendirmesi `CampaignManager : DomainService` içinde konumlandırılmıştır.
- Zaman bağımlılığı `Clock.Now` ve isteğe bağlı `evaluationTime` parametresiyle izole edildiği için birim ve entegrasyon testleri deterministiktir.

### 1.4 Vardiya Mutabakatı Event Akışı ve Dağıtık Mesajlaşma Geçişi
- `Sale.Complete(DateTime)` tamamlandığında `AddLocalEvent(new SaleCompletedEvent(...))` fırlatılır.
- `SaleCompletedShiftSummaryHandler` (`ILocalEventHandler<SaleCompletedEvent>`) aynı UnitOfWork/transaction içinde **Günlük Vardiya Özeti** (`DailyShiftSummary`) tablosunu günceller.
- **Mikroservis / Asenkron Kuyruk Geçişi:** İleride vardiya raporlaması veya ERP muhasebe aktarımı ayrı bir servise taşınmak istenirse:
  1. `BBAY.Domain.Shared` içine `[EventName("BBAY.SaleCompleted")]` özniteliğiyle `SaleCompletedEto` tanımlanır.
  2. `Sale.Complete()` içine `AddDistributedEvent(new SaleCompletedEto { ... })` eklenir (isteğe bağlı olarak ABP Outbox Pattern aktif edilir).
  3. Tüketici servis `IDistributedEventHandler<SaleCompletedEto>` implemente ederek RabbitMQ/Kafka üzerinden tamamen asenkron çalışır.

---

## 2. Kurumsal Konteyner ve CI/CD Standartları

ABP tabanlı ASP.NET Core MVC / OpenIddict uygulamalarının konteyner ve CI/CD pipeline'larında standartlaştırılan 5 temel gereksinim:

1. **İstemci Kütüphaneleri (`abp install-libs`):**
   ABP şablonları `wwwroot/libs/` dizinini kaynak kontrolü dışında tutar. Bu nedenle hem CI pipeline'da hem `Dockerfile` build aşamasında Node.js + Yarn + ABP CLI kurularak `abp install-libs` çalıştırılır.
2. **OpenIddict İmzalama Sertifikası (`openiddict.pfx`):**
   `POC2026Module` geliştirme dışı (`!IsDevelopment()`) ortamlarda `AddProductionEncryptionAndSigningCertificate("openiddict.pfx", ...)` gerektirir. CI ve Docker build adımında sertifika sağlanır; üretim ortamlarında secret kasasından (Key Vault / Kubernetes Secret) mount edilir.
3. **Container İçi HTTP + Reverse Proxy (`RequireHttpsMetadata` & `ForwardedHeaders`):**
   Yerel Docker Compose ortamında TLS termination yokken OpenIddict varsayılan olarak HTTPS ister ve `SameSite=None` cookie'leri HTTP üzerinde reddedilir. `POC2026Module.cs` içindeki `AuthServer:RequireHttpsMetadata == false` kontrolü (`DisableTransportSecurityRequirement()`, `CookiePolicyOptions` ve `ForwardedHeadersOptions`) sayesinde hem HTTP Compose ortamı hem TLS sonlandıran Ingress ortamları aynı imajla çalışır.
4. **Şema ve Seed Ayrımı (`--migrate-database`):**
   Web uygulaması ayağa kalkarken DDL çalıştırmak yerine `POC2026.dll --migrate-database` komutu ayrı bir init/job container'ı (`db-migrator`) olarak çalıştırılır; `POC2026DbSchemaMigrator` şemayı uygular ve `BBAYCampaignDataSeedContributor` idempotent şekilde başlangıç kampanyalarını ekler.
5. **Sağlık Kontrolü (`HealthCheckUrl`):**
   `AspNetCore.HealthChecks.UI` container içinde göreceli `/health-status` yerine `App__HealthCheckUrl=http://127.0.0.1:8080/health-status` ile tam loopback URL'ine yönlendirilir.
