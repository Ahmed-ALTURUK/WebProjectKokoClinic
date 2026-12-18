# KOKO Veteriner Kliniği — Randevu ve Hasta Takip Sistemi

Sakarya Üniversitesi Bilgisayar Mühendisliği **Web Programlama** dersi (2026-2027 Güz) kapsamında geliştirilen; tek bir veteriner kliniğine özel, çok dilli (TR / EN / AR-RTL), rol tabanlı web uygulaması, REST API ve MCP sunucusu.

| Alan | Değer |
|---|---|
| **Proje Başlığı** | KOKO Veteriner Kliniği — Randevu ve Hasta Takip Sistemi |
| **Öğrenci No** | `g231210551` |
| **Ad Soyad** | `Ahmad ALTURUK` |
| **Ders Grubu** | `2.A` |
| **GitHub Linki** | `https://github.com/Ahmed-ALTURUK/WebProjectKokoClinic` |

---

## 1. Proje Tanıtımı

**KOKO Veteriner Kliniği** uygulamasi  , hayvan sahiplerinin evcil hayvanlarını kaydetmesini, aşı takvimlerini ve muayene geçmişlerini takip etmesini, uygun veteriner hekimlerden çakışmasız randevu almasını; veteriner hekimlerin randevu onay/ret/tamamlama ve muayene notu süreçlerini yönetmesini; yöneticinin ise kliniğin tüm verilerini, içeriklerini ve raporlarını tek bir panelden kontrol etmesini sağlar.

### Roller ve Özellikler
- **Ziyaretçi (Herkese Açık Sayfalar):** Anasayfa (hero slider, hızlı randevu widget'ı, hizmetler, hekimler, yorumlar, son 3 blog), Hakkımızda, Hizmetlerimiz (+detay), Veteriner Hekimlerimiz (+detay), Galeri (Lightbox), Blog (+detay), SSS (Accordion), İletişim (veritabanına kaydedilir).
- **Üye (`Uye`):** Kendi kayıt olabilir; evcil hayvanlarını (isteğe bağlı fotoğraflı) ekler/düzenler/siler; hayvan detayında yaklaşan aşı uyarılarını, aşı geçmişini, randevuları ve salt-okunur muayene notlarını görür; AJAX destekli **Randevu Al** ekranından randevu oluşturur; **Randevularım** sayfasında durum filtresiyle takip eder ve `Bekliyor` durumundaki randevularını düzenler/iptal eder; profilinden kişisel erişim anahtarı (`koko_...`) üretir.
- **Veteriner Hekim (`Veteriner`):** Hesapları yalnızca Admin tarafından açılır; kendi panelinde (`/Veteriner`) bugünkü randevularını ve onay bekleyen sayısını görür; yalnızca kendi randevularını onaylar, neden girerek reddeder veya başlangıç zamanı geldikten sonra tamamlar; tamamlanan randevulara `MuayeneNotu` yazar/günceller; yalnızca kendisinden randevusu bulunan hastaların geçmişini ve aşı kayıtlarını yönetir.
- **Yönetici (`Admin`):** `/Admin` panelinde klinik bilgileri, 7 günlük çalışma saatleri, hizmetler, uzmanlık alanları, veteriner hesapları ve haftalık müsaitlik pencereleri, randevular (tüm CRUD + onay/ret/tamamlama), aşı kayıtları, muayene notları (görüntüleme/silme), blog/SSS/yorum/galeri içerikleri, iletişim mesajları ve üye listesini yönetir; `/api/raporlar/hizmetler` üzerinden ciro raporu alır.

### Kullanılan Teknolojiler ve Mimari
- **Platform:** ASP.NET Core MVC, .NET 10 (LTS), C#
- **Veritabanı & ORM:** SQL Server (LocalDB), Entity Framework Core 10 (Code First + Migrations), LINQ
- **Kimlik & Yetkilendirme:** ASP.NET Core Identity (Roller: `Admin`, `Veteriner`, `Uye`) + özel `KokoToken` Bearer doğrulama işleyicisi (SHA-256)
- **Arayüz:** Bootstrap 5 (`bootstrap.rtl.min.css` Arapça için), HTML5, CSS3, JavaScript, jQuery, jQuery Validation Unobtrusive, Montserrat & Cairo yazı tipleri
- **API & MCP:** ASP.NET Core OpenAPI (`/openapi/v1.json`), Swagger UI (`/api-docs`), resmi `ModelContextProtocol.AspNetCore` SDK (`/mcp` Streamable HTTP)
- **Test:** xUnit + EF Core SQLite In-Memory (**61 birim testi**)
- **Mimari İlke:** Tüm iş kuralları, sahiplik kontrolleri (`ICurrentUser`) ve hata kodları (`Result` / `Result<T>`) **Services** katmanında tek bir yerde toplanmıştır. MVC controller'ları, REST API controller'ları ve MCP araçları incedir ve **aynı servisleri** çağırır.

---

## 2. Veritabanı Modeli (ER Diyagramı)

```mermaid
erDiagram
    ApplicationUser ||--o{ AspNetUserRoles : "rol atamasi"
    IdentityRole ||--o{ AspNetUserRoles : "icerir"
    ApplicationUser ||--o{ KisiselErisimAnahtari : "olusturur"
    ApplicationUser ||--o| Veteriner : "hekim hesabi"
    ApplicationUser ||--o{ EvcilHayvan : "sahip olur"

    Veteriner ||--o{ VeterinerMusaitlik : "calisma saatleri"
    Veteriner ||--o{ VeterinerHizmet : "verir"
    Hizmet ||--o{ VeterinerHizmet : "kapsar"
    Veteriner ||--o{ VeterinerUzmanlik : "uzmanlasir"
    UzmanlikAlani ||--o{ VeterinerUzmanlik : "alan"

    EvcilHayvan ||--o{ AsiKaydi : "asi gecmisi"
    Veteriner ||--o{ AsiKaydi : "uygular"

    EvcilHayvan ||--o{ Randevu : "randevulari"
    Hizmet ||--o{ Randevu : "hizmet turu"
    Veteriner ||--o{ Randevu : "atanan hekim"
    Randevu ||--o| MuayeneNotu : "muayene kaydi"

    ApplicationUser {
        string Id PK
        string UserName UK
        string Email
        string AdSoyad
        string Telefon
    }

    KisiselErisimAnahtari {
        int Id PK
        string KullaniciId FK
        string Ad
        string TokenHash UK "SHA-256"
        string Onek "ilk 8 karakter"
        datetime OlusturmaTarihi
        datetime SonKullanimTarihi
        bool IptalMi
    }

    KlinikBilgi {
        int Id PK
        string Ad
        string Adres
        string Telefon
        string AcilTelefon
        string Eposta
        string HakkimizdaMetni
    }

    KlinikCalismaSaati {
        int Id PK
        int Gun UK "DayOfWeek"
        time AcilisSaati
        time KapanisSaati
        bool KapaliMi
    }

    Hizmet {
        int Id PK
        string Ad
        string Aciklama
        int SureDakika "5-480"
        decimal Ucret "decimal(10,2)"
        string IkonAdi
        bool AktifMi
    }

    UzmanlikAlani {
        int Id PK
        string Ad UK
    }

    Veteriner {
        int Id PK
        string AdSoyad
        string Unvan
        string Biyografi
        string FotografYolu
        string KullaniciId FK "UK, 1-1"
        bool AktifMi
    }

    VeterinerMusaitlik {
        int Id PK
        int VeterinerId FK
        int Gun "DayOfWeek"
        time BaslangicSaati
        time BitisSaati
    }

    EvcilHayvan {
        int Id PK
        string Ad
        int Tur "EvcilHayvanTuru"
        string Irk
        date DogumTarihi
        decimal Kilo "decimal(10,2)"
        string FotografYolu
        string SahipId FK
    }

    AsiKaydi {
        int Id PK
        int EvcilHayvanId FK
        string AsiAdi
        date YapildigiTarih
        date SonrakiDozTarihi
        int VeterinerId FK "nullable"
        string Notlar
    }

    Randevu {
        int Id PK
        int EvcilHayvanId FK
        int HizmetId FK
        int VeterinerId FK
        datetime Baslangic
        datetime Bitis
        int SureDakika "snapshot"
        decimal Ucret "snapshot"
        int Durum "RandevuDurumu"
        string SahipNotu
        string RedNedeni
    }

    MuayeneNotu {
        int Id PK
        int RandevuId FK "UK, 1-1"
        string Bulgular
        string Tani
        string Tedavi
        string Notlar
        datetime Tarih
    }
```

### Tablo Açıklamaları ve Tasarım Kararları
- **`ApplicationUser` & `KisiselErisimAnahtari`:** Identity kullanıcılarına `AdSoyad` ve `Telefon` eklenmiştir. Erişim anahtarlarının yalnızca SHA-256 özeti (`TokenHash`) ve ilk 8 karakteri (`Onek`) saklanır.
- **`KlinikBilgi` & `KlinikCalismaSaati`:** Tek satırlık klinik profili ve haftanın 7 günü için tekil açılış/kapanış saatleri.
- **`Hizmet`, `UzmanlikAlani`, `Veteriner`, `VeterinerMusaitlik`:** Veteriner-Hizmet ve Veteriner-Uzmanlık çoka-çok (`many-to-many`) ilişkidedir. Randevu geçmişi bulunan `Hizmet` veya `Veteriner` kayıtları kalıcı silinmez, `AktifMi = false` yapılır.
- **`EvcilHayvan` & `AsiKaydi`:** Her hayvan bir `ApplicationUser` sahibine bağlıdır. Aşı kayıtları geçmiş ve yaklaşan doz tarihlerini (`SonrakiDozTarihi`) tutar.
- **`Randevu` & `MuayeneNotu`:** Randevu oluşturulurken `SureDakika` ve `Ucret` değerleri hizmetten **anlık görüntü (snapshot)** olarak kopyalanır; hizmet ücreti sonradan değişse bile eski randevu kayıtları etkilenmez. `MuayeneNotu`, `Randevu` ile 1-1 ilişkilidir.
- **İçerik Tabloları:** `BlogYazisi`, `Sss`, `MusteriYorumu`, `GaleriFoto`, `IletisimMesaji`.

---

## 3. Ekran Görüntüleri

> Aşağıdaki ekran görüntülerini `docs/screenshots/` klasörüne belirtilen adlarla kaydedin.

| # | Dosya Adı | Açıklama |
|---|---|---|
| 1 | `docs/screenshots/01-anasayfa-tr.png` | Anasayfa (Türkçe — hero, hızlı randevu, hizmetler) |
| 2 | `docs/screenshots/02-anasayfa-ar-rtl.png` | Anasayfa (Arapça — sağdan sola RTL düzeni ve Cairo yazı tipi) |
| 3 | `docs/screenshots/03-randevu-al.png` | Üye "Randevu Al" ekranı (AJAX ile yüklenen hekim ve 15 dk saatler) |
| 4 | `docs/screenshots/04-hayvan-detay.png` | Evcil hayvan detay sayfası (yaklaşan aşı uyarısı ve muayene notu) |
| 5 | `docs/screenshots/05-veteriner-panel.png` | Veteriner hekim paneli (Onayla / Reddet modal / Tamamla / Muayene Notu) |
| 6 | `docs/screenshots/06-admin-panel.png` | Yönetici paneli (Dashboard ve Randevular) |
| 7 | `docs/screenshots/07-swagger-api.png` | Swagger UI (`/api-docs`) üzerinde örnek REST API isteği ve 200/201 yanıtı |
| 8 | `docs/screenshots/08-vscode-mcp.png` | VS Code Agent modunda MCP araçlarının çalıştırılması (`Pamuk`'un aşı takvimi / randevu) |

![Anasayfa](docs/screenshots/01-anasayfa-tr.png)
![Anasayfa Arapça RTL](docs/screenshots/02-anasayfa-ar-rtl.png)
![Randevu Al](docs/screenshots/03-randevu-al.png)
![Evcil Hayvan Detay](docs/screenshots/04-hayvan-detay.png)
![Veteriner Paneli](docs/screenshots/05-veteriner-panel.png)
![Yönetici Paneli](docs/screenshots/06-admin-panel.png)
![Swagger UI](docs/screenshots/07-swagger-api.png)
![VS Code MCP](docs/screenshots/08-vscode-mcp.png)

---

## 4. REST API

- **OpenAPI Belgesi:** `http://localhost:5048/openapi/v1.json`
- **Swagger UI:** `http://localhost:5048/api-docs`
- **Hazır İstek Dosyası:** `src/Koko.Web/Koko.http`
- **Kimlik Doğrulama:** `ApiAccess` politikası Cookie veya `Authorization: Bearer koko_...` kabul eder. Yetkisiz API istekleri **asla** giriş sayfasına yönlendirilmez; `401` / `403` JSON (`ProblemDetails`) döner.

| Metot | Uç Nokta | Yetki | Durum Kodları | Açıklama |
|---|---|---|---|---|
| `GET` | `/api/veterinerler?uzmanlik=&hizmetId=` | Herkese açık | `200` | Aktif veterinerleri uzmanlık/hizmet filtresiyle DTO olarak listeler |
| `GET` | `/api/veterinerler/uygun?hizmetId=&tarih=yyyy-MM-dd` | Herkese açık | `200`, `400`, `404` | Hizmet ve tarihe göre 15 dakikalık boş saatleri hekim bazlı döndürür |
| `GET` | `/api/hayvanlar/{id}/asilar` | `ApiAccess` (Sahip / İlgili Hekim / Admin) | `200`, `401`, `404` | Hayvanın `{ gecmis[], yaklasan[] }` aşı kayıtlarını döndürür (yetkisizde `404`) |
| `GET` | `/api/raporlar/hizmetler?baslangic=&bitis=` | `ApiAccess` + `Admin` | `200`, `400`, `401`, `403` | Yalnızca `Onaylandi` + `Tamamlandi` randevular üzerinden LINQ `GroupBy` ile hizmet bazlı adet ve ciro raporu |
| `POST` | `/api/randevular` | `ApiAccess` + `Uye` | `201`, `400`, `401`, `403`, `404`, `409` | Yeni `Bekliyor` randevu oluşturur (`Location` başlığı ile); çakışmada `409 Conflict` döner |
| `GET` | `/api/randevular/{id}` | `ApiAccess` (Sahip / Hekim / Admin) | `200`, `401`, `404` | Tek randevu detay DTO'sunu döndürür (`Location` hedefi) |

### Örnek İstek ve Yanıt (`201 Created`)
```http
POST /api/randevular HTTP/1.1
Host: localhost:5048
Authorization: Bearer koko_<anahtariniz>
Content-Type: application/json

{
  "evcilHayvanId": 1,
  "hizmetId": 1,
  "veterinerId": 1,
  "baslangic": "2027-02-09T10:00:00",
  "sahipNotu": "Yıllık genel kontrol"
}
```
```http
HTTP/1.1 201 Created
Location: http://localhost:5048/api/randevular/12
Content-Type: application/json; charset=utf-8

{
  "id": 12,
  "evcilHayvanId": 1,
  "evcilHayvanAd": "Pamuk",
  "hizmetId": 1,
  "hizmetAd": "Genel Muayene",
  "veterinerId": 1,
  "veterinerAdSoyad": "Dr. Elif Kaya",
  "baslangic": "2027-02-09T10:00:00",
  "bitis": "2027-02-09T10:30:00",
  "sureDakika": 30,
  "ucret": 500.00,
  "durum": 0,
  "sahipNotu": "Yıllık genel kontrol"
}
```

### Örnek Çakışma Yanıtı (`409 Conflict`)
```http
HTTP/1.1 409 Conflict
Content-Type: application/problem+json; charset=utf-8

{
  "title": "HekimCakisma",
  "status": 409,
  "detail": "Seçilen veteriner hekimin bu saat aralığında başka bir randevusu bulunmaktadır.",
  "errorCode": "HekimCakisma"
}
```

---

## 5. MCP Sunucusu ve Araçları

Uygulama, resmi `ModelContextProtocol.AspNetCore` paketi ile `/mcp` adresinde **Streamable HTTP** MCP sunucusu barındırır. Yalnızca `KokoToken` (`Authorization: Bearer koko_...`) kabul eder; tarayıcı Cookie'si ile `/mcp` çağrısı `401` döndürür.

| Araç Adı | Parametreler | Açıklama |
|---|---|---|
| `hizmetleri_listele` | *(yok)* | Aktif hizmetleri (`id`, `ad`, `sureDakika`, `ucret`) listeler |
| `hayvanlarim` | *(yok)* | Yalnızca anahtar sahibi üyenin evcil hayvanlarını döndürür |
| `uygun_saatler` | `hizmetId: int`, `tarih: "yyyy-MM-dd"` | Belirtilen hizmet ve tarihteki uygun hekimleri ve 15 dk boş saatleri döndürür |
| `asi_takvimi` | `hayvanAdi: string` | Yalnızca çağıran üyenin belirtilen addaki hayvanının geçmiş/yaklaşan aşılarını döndürür (başkasının hayvanında `"bulunamadı"`) |
| `randevu_olustur` | `hayvanAdi`, `hizmetId`, `veterinerId`, `tarihSaat ("yyyy-MM-ddTHH:mm")`, `sahipNotu?` | `RandevuService` üzerinden `Bekliyor` randevu açar; kural ihlali veya çakışmada Türkçe nedenini döndürür |

### MCP Inspector ile Test
1. `dotnet run --project src/Koko.Web --launch-profile http` ile uygulamayı başlatın.
2. Üye olarak giriş yapıp **Profilim → Erişim Anahtarlarım** sayfasından bir `koko_...` anahtarı oluşturun.
3. Yeni bir terminalde `npx @modelcontextprotocol/inspector` çalıştırın.
4. **Transport Type:** `Streamable HTTP`, **URL:** `http://localhost:5048/mcp`, **Custom Header:** `Authorization: Bearer <anahtar>` girip **Connect** düğmesine basın.

### VS Code Agent Modu ile Bağlanma
Proje kökündeki `.vscode/mcp.json` dosyası hazırdır (gerçek anahtar içermez; bağlanırken şifre giriş kutusuyla `koko-token` ister):
1. Uygulamayı `http://localhost:5048` üzerinde başlatın.
2. VS Code'da **Copilot Chat → Agent** modunu açın ve `.vscode/mcp.json` içindeki `koko` sunucusunu başlatın (**Start**).
3. Örnek sorular:
   - *"Pamuk'un bir sonraki aşısı ne zaman?"* → Tohumlanmış yaklaşan aşı tarihini döndürür.
   - *"Maviş'in aşı takvimi nedir?"* → Başka üyeye ait olduğu için `"bulunamadı"` yanıtı verir.
   - *"Pamuk için uygun bir saate genel muayene randevusu oluştur."* → `Bekliyor` randevu açar ve hekim panelinde görünür.

---

## 6. İş Kuralları

### Randevu Kuralları (`RandevuService`)
`[Baslangic, Baslangic + Hizmet.SureDakika)` aralığında bir randevu yalnızca **tüm** koşullar sağlandığında oluşturulur:
1. Başlangıç zamanı gelecekte olmalıdır (`GecmisTarih`).
2. Hizmet ve veteriner aktif olmalı, veteriner bu hizmeti veriyor olmalıdır (`HizmetVerilmiyor`).
3. Aralık o günkü klinik çalışma saatlerinin tamamı içinde olmalı ve klinik kapalı olmamalıdır (`KlinikKapali`).
4. Aralık veterinerin o günkü müsaitlik pencerelerinden **en az birinin** tamamı içinde olmalıdır (`HekimMusaitDegil`).
5. Veterinerin çakışan `Bekliyor` veya `Onaylandi` randevusu olmamalıdır (`HekimCakisma`). Çakışma koşulu: `a.Baslangic < b.Bitis && b.Baslangic < a.Bitis` (bitiş = sonraki başlangıç olan arka arkaya randevular serbesttir; `Reddedildi` randevular bloklamaz).
6. Hayvan çağıran üyeye ait olmalı (`Bulunamadi`) ve hayvanın çakışan başka bir randevusu olmamalıdır (`HayvanCakisma`).
7. Aynı anda gelen iki isteğin ikisinin birden geçmemesi için veteriner bazlı `SemaphoreSlim` kilidi ve veritabanı işlemi (`Transaction`) kullanılır.

### Durum Geçişleri ve Sahiplik
- `Bekliyor` → Üye düzenleyebilir/silebilir; Veteriner (yalnızca kendi randevusu) veya Admin onaylayabilir (`OnaylaAsync` çakışmayı yeniden kontrol eder) ya da neden girerek reddedebilir (`ReddetAsync`).
- `Onaylandi` → Başlangıç zamanı geldikten sonra Veteriner (kendi randevusu) veya Admin `Tamamlandi` yapabilir (`TamamlaAsync`).
- `Tamamlandi` → Yalnızca o randevunun veterineri `MuayeneNotu` yazabilir/düzenleyebilir; Admin görebilir/silebilir; hayvan sahibi salt-okunur görür.
- **Gelir/Rapor:** Yalnızca `Onaylandi` ve `Tamamlandi` durumundaki randevular sayılır.
- **Sahiplik Güvenliği:** Yetkisiz ID erişimleri (URL değiştirerek başka üyenin hayvanına/randevusuna/aşısına bakma) varlığı ifşa etmemek için `404 NotFound` döndürür.

---

## 7. Kurulum ve Çalıştırma

### Gereksinimler
- .NET 10 SDK
- SQL Server LocalDB
- `dotnet-ef` aracı (`dotnet tool install --global dotnet-ef`)
- Node.js *(yalnızca MCP Inspector için)*

### Adımlar
```bash
git clone https://github.com/Ahmed-ALTURUK/WebProjectKokoClinic.git
cd WebProjectKokoClinic
dotnet ef database update --project src/Koko.Web
dotnet run --project src/Koko.Web --launch-profile http
```
- Uygulama açılışında migration ve örnek veriler (`DbSeeder`) otomatik olarak ve idempotent biçimde uygulanır.
- Şifreli bir SQL Server bağlantısı kullanılacaksa bağlantı dizesi kesinlikle dosyaya yazılmaz, `dotnet user-secrets` ile verilir:
  ```bash
  dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<bağlantı dizesi>" --project src/Koko.Web
  ```
- Tüm testleri çalıştırmak için:
  ```bash
  dotnet test Koko.sln
  ```

### Varsayılan Hesaplar (Tüm Demo Şifreleri: `sau`)
| Rol | E-posta | Not |
|---|---|---|
| **Admin** | `appsettings.json` → `Seed:AdminEmail` | Varsayılan şifre `sau` |
| **Veteriner** | `vet1@koko.local`, `vet2@koko.local`, `vet3@koko.local` | Dr. Elif Kaya, Dr. Mert Demir, Dr. Zeynep Arslan |
| **Üye** | `uye1@koko.local` (`Pamuk`, `Karabaş`), `uye2@koko.local` (`Maviş`) | Örnek hayvanlar, aşılar ve randevular hazır gelir |

### Çoklu Dil ve RTL Desteği
Üst menüdeki **TR | EN | AR** bağlantıları çerez tabanlı dil seçimi yapar. Tüm arayüz metinleri, enum adları ve doğrulama mesajları `SharedResource(.en/.ar).resx` (314 senkronize anahtar) üzerinden gelir. Arapça seçildiğinde `<html dir="rtl" lang="ar">`, `bootstrap.rtl.min.css` ve `Cairo` yazı tipi otomatik etkinleşir.
