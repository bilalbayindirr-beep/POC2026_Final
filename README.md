# POC2026 — ABP Framework 11 DDD (Fuel & Dry) + Docker + CI/CD Referans Projesi

Bu çözüm, **ABP Framework 11.0 (.NET 11.0)** ve **modüler DDD katmanlı mimari** (`modules/bbay`) kullanılarak geliştirilmiş, tek komutla container üzerinde ayağa kalkan ve GitHub Actions ile standart CI/CD akışına bağlanmış **Akaryakıt + Market (Fuel & Dry) Çapraz Kampanya ve Karma Satış** referans projesidir.

---

## 1. Üç Yıllık Hedeflerle Bağlantı

| Hedef | Projede Karşılığı |
|---|---|
| **[Critical Few] ABP İçin Standart CI/CD Pipeline** | `.github/workflows/ci.yml` içinde `abp install-libs`, `openiddict.pfx`, `dotnet build/test`, Docker multi-stage build, `DbMigrator` (`--migrate-database`), smoke test ve GHCR release şablonu. |
| **[Learning] Containerizasyon Standardizasyonu** | `Dockerfile`, `.dockerignore`, `.env.example` ve `docker-compose.yml` ile SQL Server 2022 + `db-migrator` + `poc2026-web` (`http://localhost:8080`) tek komutla ayağa kalkar. |
| **[Learning] ABP DDD & Ekip Geri Bildirim Döngüsü** | `modules/bbay/src/*` içindeki gerçek Fuel + Dry çapraz kampanya domain'i, 5 dakikalık canlı demo akışı ve `docs/team-evaluation.md` geri bildirim şablonu. |

---

## 2. Çözüm ve DDD Klasör Yapısı

Mevcut ABP şablon klasör yapısı korunmuştur:

```text
POC2026/
├── .github/workflows/ci.yml        # Standart ABP CI/CD pipeline
├── docs/
│   ├── architecture-and-cicd.md    # DDD kararları + ABP CI/CD & Container rehberi
│   └── team-evaluation.md          # 5 dk demo rehberi + ekip değerlendirme formu
├── Dockerfile                      # Web + DbMigrator için multi-stage imaj
├── docker-compose.yml              # SQL Server 2022 + db-migrator + poc2026-web
├── .env.example                    # Standart ortam değişkenleri şablonu
├── POC2026.slnx                    # Host + BBAY modül + tüm test projeleri
├── POC2026/                        # ABP Host (MVC, OpenIddict, EF Migrations, --migrate-database)
├── POC2026.Tests/                  # Host uçtan uca entegrasyon testleri
└── modules/bbay/                   # Fuel & Dry DDD Modülü
    ├── src/
    │   ├── BBAY.Domain.Shared/     # Enum'lar, sabitler, hata kodları, tr/en lokalizasyon
    │   ├── BBAY.Domain/            # Money (VO), Sale, FuelSaleLine, DrySaleLine, CrossCampaignRule, CampaignManager, LocalEvent & Seed
    │   ├── BBAY.Application.Contracts/ # Permissions & DTO'lar & AppService arayüzleri
    │   ├── BBAY.Application/       # SaleAppService & CampaignAppService
    │   ├── BBAY.EntityFrameworkCore/ # IBBAYDbContext & OwnsOne Fluent API
    │   ├── BBAY.HttpApi/           # Modül HttpApi katmanı
    │   ├── BBAY.HttpApi.Client/    # İstemci proxy katmanı
    │   └── BBAY.Web/               # Razor Pages (/BBAY & /BBAY/Campaigns) + Menü
    └── test/                       # BBAY.Domain.Tests, BBAY.Application.Tests, BBAY.EntityFrameworkCore.Tests
```

---

## 3. Tek Komutla Kurulum ve Çalıştırma

### Seçenek A: Docker Compose (Önerilen — Sıfır Yerel Bağımlılık)

```bash
cp .env.example .env
docker compose up --build -d
```

- **Web & Demo UI:** `http://localhost:8080`
- **Karma Satış Simülatörü:** `http://localhost:8080/BBAY`
- **Kampanya Kuralları:** `http://localhost:8080/BBAY/Campaigns`
- **Swagger API:** `http://localhost:8080/swagger`
- **Health Check:** `http://localhost:8080/health-status`
- **Varsayılan Demo Girişi:** `admin` / `Password1`

Durdurmak için:

```bash
docker compose down
```

### Seçenek B: Yerel .NET 11 SDK ile Çalıştırma

1. İstemci kütüphaneleri eksikse (`POC2026/wwwroot/libs`):
   ```bash
   cd POC2026 && abp install-libs
   ```
2. Veritabanı migration ve seed (`POC2026/appsettings.json` bağlantı dizesine göre):
   ```bash
   dotnet run --project POC2026/POC2026.csproj -- --migrate-database
   ```
3. Uygulamayı başlatma ve testleri koşma:
   ```bash
   dotnet test POC2026.slnx -c Release
   dotnet run --project POC2026/POC2026.csproj
   ```

---

## 4. 5 Dakikalık Canlı Ekip Demo Akışı

1. **00:00 – 01:00 | Giriş & Seeded Kampanyalar:** `admin` / `Password1` ile giriş yapın ve `/BBAY/Campaigns` ekranında `BBAYCampaignDataSeedContributor` ile hazır gelen **2 Aktif + 1 Süresi Dolmuş** kampanyayı gösterin.
2. **01:00 – 02:30 | Çapraz Kampanya Başarı Senaryosu:** `/BBAY` ekranında **"+ 1.200 ₺ Kurşunsuz 95 (30L x 40₺)"** ve **"+ 2x Filtre Kahve (80 ₺)"** butonlarına basın. `CampaignManager` otomatik olarak 1.000 TL eşiğini doğrulayıp Kahvede **%50 (80 TRY)** indirim uygular (`Net: 1.280 TRY`). **"Satışı Tamamla (Fiş Kes)"** butonuna tıklayın; üstteki **Günlük Vardiya Özeti** kartlarının `ILocalEventHandler<SaleCompletedEvent>` aracılığıyla anında güncellendiğini gösterin.
3. **02:30 – 03:30 | Domain Koruma & Lokalize `BusinessException`:**
   - **"Hata Testi: 0 Litre Ekle"** butonuna tıklayarak `"Negatif veya sıfır litre girilemez"` domain hatasını gösterin.
   - Sepeti temizleyip kampanya seçiciden **`[SÜRESİ DOLMUŞ - Hata Testi]`** kuralını seçin ve **"Satışı Tamamla"** butonuna basarak `"Seçilen kampanyanın süresi ... tarihinde dolmuş"` hatasını canlı görün.
4. **03:30 – 04:30 | Auto API & Swagger + Testler:** `/swagger` üzerinden `Sale` ve `Campaign` uç noktalarının manuel Controller yazılmadan otomatik oluştuğunu gösterin.
5. **04:30 – 05:00 | CI/CD & Docker Özeti:** `.github/workflows/ci.yml` ve `Dockerfile` katmanlarını özetleyip `docs/team-evaluation.md` üzerinden ekipten geri bildirim toplayın.

---

## 5. Sorun Giderme (Troubleshooting)

- **OpenIddict HTTPS / Cookie hatası (HTTP container):** Container içinde HTTPS olmadan test ediyorsanız `AuthServer__RequireHttpsMetadata=false`, `App__SelfUrl=http://localhost:8080` ve `AuthServer__Authority=http://localhost:8080` değerlerinin birebir aynı origin'de olduğundan emin olun.
- **`wwwroot/libs` boş / CSS-JS yüklenmiyor:** `POC2026` klasöründe `abp install-libs` komutunu çalıştırın (Docker build bunu otomatik yapar).
- **`openiddict.pfx` bulunamadı:** `dotnet dev-certs https -ep POC2026/openiddict.pfx -p 57f95206-f2c6-48e3-99c6-5d39c1d03214` ile sertifika üretin.
- **SQL Server bağlantı hatası:** `docker compose ps` ile `poc2026-sqlserver` durumunun `healthy` olduğunu ve `MSSQL_SA_PASSWORD` değerinin SQL Server karmaşıklık politikasını karşıladığını kontrol edin.
