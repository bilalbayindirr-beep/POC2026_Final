# Ekip Demo Senaryosu ve Geri Bildirim Döngüsü (Feedback Loop)

## 1. 5 Dakikalık Canlı Demo Zaman Çizelgesi

| Süre | Adım | Gösterilecek Özellik |
|---|---|---|
| `00:00 - 01:00` | Modül yapısı & `docker compose up` | `modules/bbay` DDD katmanları, `/BBAY/Campaigns` sayfasındaki seeded aktif ve süresi dolmuş kurallar. |
| `01:00 - 02:30` | Mutlu Yol Karma Satış | `/BBAY` üzerinden **1.200 ₺ Kurşunsuz 95 + 2x Filtre Kahve** eklenmesi, `CampaignManager` ile %50 (80 ₺) indirim, fiş kesme ve `ILocalEventHandler` ile vardiya özetinin anlık güncellenmesi. |
| `02:30 - 03:30` | Domain Invariant & Exception Handling | **0 Litre** ile `BBAY:InvalidFuelLiters` hatası; süresi dolmuş kampanya seçerek `BBAY:CampaignExpired` Türkçe lokalize hatasının UI'da otomatik gösterimi. |
| `03:30 - 04:30` | Auto API, Swagger & Testler | `/swagger` üzerinde `Sale` / `Campaign` uç noktaları ve `dotnet test POC2026.slnx` ile SQLite In-Memory testlerinin koşumu. |
| `04:30 - 05:00` | CI/CD & Container Özeti | `.github/workflows/ci.yml` (`build-and-test` → `docker-package-and-smoke`) ve `Dockerfile` multi-stage akışı. |

---

## 2. Ekip Değerlendirme Formu

Demo sonrası ekip üyelerinin aşağıdaki başlıkları **1 (Zayıf) – 5 (Çok İyi)** arasında puanlaması ve notlarını eklemesi beklenir:

| Değerlendirme Kriteri | Puan (1-5) | Güçlü Yönler / İyileştirme Önerileri |
|---|---|---|
| **ABP DDD Katmanlaşması (`modules/bbay`)** — `ValueObject`, Aggregate kapsülleme, Domain Service anlaşılırlığı | | |
| **Local Event Bus & Exception Handling** — İş kurallarının UI/API'dan ayrışması | | |
| **Docker & Tek Komutla Kurulum** — Yerel geliştirme ortamı standardizasyonu | | |
| **GitHub Actions CI/CD Şablonu** — Mevcut projelerimize uyarlanabilirliği | | |
| **Genel Ekip Benimseme Potansiyeli** — Yeni projelerde referans şablon olarak kullanımı | | |

---

## 3. Açık Sorular ve Karar Kaydı (Action Items)

1. Yeni servislerde **Modüler (`modules/*`)** yaklaşımı mı yoksa **Single-Layer (`app-nolayers`)** yaklaşımı mı standartlaştıracağız?
2. `OpenIddict` prod sertifika yönetimini CI/CD'de hangi secret kasasından (Azure Key Vault / GitHub Secrets / Kubernetes Secret) besleyeceğiz?
3. `DailyShiftSummary` veya muhasebe entegrasyonları için `ILocalEventHandler` yerine `IDistributedEventBus` + Outbox Pattern geçişine ne zaman ihtiyaç duyacağız?

| Karar / Aksiyon Maddesi | Sorumlu | Hedef Tarih | Durum |
|---|---|---|---|
| | | | Açık |
