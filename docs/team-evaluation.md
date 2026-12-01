# Fonksiyonel Kabul Senaryoları ve Mimari Değerlendirme Kılavuzu

Bu doküman, **Akaryakıt & Market (Fuel & Dry) Birleşik Kasa ve Çapraz Kampanya Modülü** için teknik inceleme (*Architecture Review*) ve fonksiyonel kabul (*UAT*) adımlarını tanımlar.

---

## 1. Fonksiyonel Kabul Akışı

| Adım | Modül / Uç Nokta | Doğrulama Kriteri |
|---|---|---|
| **1. Ortam & Kampanya Tanımları** | `docker compose up -d` → `/BBAY/Campaigns` | `db-migrator` sonrası 2 aktif ve 1 süresi geçmiş örnek kampanyanın (`BBAYCrossCampaignRules`) listelenmesi; `BBAY.Campaigns.Create` ve `Manage` yetkilerinin çalışması. |
| **2. Eşik Üstü Karma Satış** | `/BBAY` | `30 L × 40 TRY` Kurşunsuz 95 (`1.200 TRY`) + `2 × 80 TRY` Filtre Kahve (`160 TRY`) sepetinde `CampaignManager` ile `%50` (`80 TRY`) çapraz indirim uygulanması ve fiş kesilmesi (`1.280 TRY`). |
| **3. Vardiya Mutabakatı** | `/BBAY` (Üst KPI Kartları) | Fiş tamamlandığında `SaleCompletedEvent` → `SaleCompletedShiftSummaryHandler` üzerinden vardiya fiş adedi, litre, ciro ve indirim toplamlarının güncellenmesi. |
| **4. İş Kuralı ve Validasyonlar** | `/BBAY` | `0` litre girişinde `BBAY:InvalidFuelLiters`, boş sepet kapatmada `BBAY:EmptySaleCannotBeCompleted`, tarihi geçmiş kampanya seçiminde `BBAY:CampaignExpired` lokalize hatalarının dönmesi. |
| **5. API & Otomatik Doğrulama** | `/swagger` & `dotnet test POC2026.slnx` | `/api/app/sale` ve `/api/app/campaign` sözleşmelerinin Swagger'da yayınlanması ve birim/entegrasyon testlerinin hatasız geçmesi. |

---

## 2. Teknik Değerlendirme Matrisi

| Değerlendirme Alanı | Puan (1–5) | İnceleme Notları / İyileştirme Önerileri |
|---|---|---|
| **DDD Katmanlaşması (`modules/bbay`)** — `Money` `ValueObject`, Aggregate kapsülleme, Domain Service sınırları | | |
| **İş Kuralı Ayrışması & Event Bus** — `BusinessException` lokalizasyonu ve `ILocalEventHandler` vardiya mutabakatı | | |
| **Konteyner Standardizasyonu** — `Dockerfile` (`abp install-libs`, `openiddict.pfx`) ve `docker-compose.yml` | | |
| **CI/CD Kalite Kapısı** — `.github/workflows/ci.yml` derleme, test ve container smoke testi | | |
| **Üretim Yaygınlaştırma Hazırlığı** — Mevcut istasyon/POS servisleriyle entegrasyon uygunluğu | | |

---

## 3. Mimari Karar ve Aksiyon Kaydı

1. Yeni modüllerde **Modüler DDD (`modules/*`)** paket yapısının mı yoksa **Single-Layer (`app-nolayers`)** yapısının mı standartlaştırılacağı.
2. Prodüksiyon ortamında `OpenIddict` şifreleme/imzalama sertifikalarının hangi secret yönetim aracından (Azure Key Vault / Kubernetes Secret) besleneceği.
3. Vardiya özeti ve ERP muhasebe aktarımlarında `ILocalEventHandler` yerine `IDistributedEventBus` + ABP Outbox Pattern geçiş zamanlaması.

| Karar / Aksiyon Maddesi | Sorumlu | Hedef Tarih | Durum |
|---|---|---|---|
| | | | Açık |
