# KOKO Veteriner Kliniği

Veteriner kliniği randevu ve hasta takip sistemi (ASP.NET Core MVC, .NET 10).

| Alan | Değer |
|---|---|
| Proje Başlığı | KOKO Veteriner Kliniği |
| Öğrenci No | OGRENCI_NO |
| Ad Soyad | AD SOYAD |
| Ders Grubu | DERS_GRUBU |
| GitHub Linki | https://github.com/KULLANICI/koko-veteriner |

## Kurulum

### Gereksinimler
- .NET 10 SDK
- SQL Server LocalDB (Visual Studio ile veya SQL Server Express LocalDB olarak gelir)
- Entity Framework Core aracı: `dotnet tool install --global dotnet-ef`
- Node.js (yalnızca MCP Inspector için)
- Git

### Adımlar
1. Projeyi klonlayın ve klasöre girin:
   ```bash
   git clone https://github.com/KULLANICI/koko-veteriner.git
   cd koko-veteriner
   ```
2. Bağlantı dizesi `src/Koko.Web/appsettings.json` içinde varsayılan olarak LocalDB'yi kullanır
   (`Server=(localdb)\MSSQLLocalDB;Database=KokoVet;Trusted_Connection=True;...`), şifre içermez.
   Şifreli farklı bir SQL Server kullanacaksanız bağlantı dizesini **user-secrets** ile verin
   (dosyaya yazmayın):
   ```bash
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<bağlantı dizesi>" --project src/Koko.Web
   ```
3. Veritabanını oluşturun (migration'ları uygular):
   ```bash
   dotnet ef database update --project src/Koko.Web
   ```
4. Uygulamayı çalıştırın:
   ```bash
   dotnet run --project src/Koko.Web
   ```
   Uygulama açılırken veritabanı migration'ları otomatik uygulanır ve roller (Admin, Veteriner, Uye)
   ile yönetici hesabı oluşturulur.
5. Testleri çalıştırmak için:
   ```bash
   dotnet test
   ```

### Yönetici hesabı
E-posta ve şifre `appsettings.json` içindeki `Seed:AdminEmail` ve `Seed:AdminPassword` değerlerinden okunur.
Varsayılan e-posta `OGRENCI_NO@sakarya.edu.tr` yer tutucusudur; kendi öğrenci numaranızla değiştirin.

### Diller
Site Türkçe (varsayılan), İngilizce ve Arapça (sağdan sola) destekler. Dil, üst menüdeki TR | EN | AR bağlantılarıyla değiştirilir.

---

## REST API ve Swagger UI
- OpenAPI belgesi: `http://localhost:5048/openapi/v1.json`
- Swagger UI: `http://localhost:5048/api-docs`
- Örnek istekler: `src/Koko.Web/Koko.http`
- Kimlik doğrulama: **Profilim → Erişim Anahtarlarım** sayfasından `koko_...` biçiminde kişisel erişim anahtarı oluşturun ve `Authorization: Bearer <anahtar>` başlığıyla gönderin.

---

## MCP Sunucusu ve Test Rehberi

Uygulama, resmi `ModelContextProtocol.AspNetCore` paketi ile **Streamable HTTP** taşımasını kullanarak `/mcp` adresinde bir MCP sunucusu sunar. `/mcp` ucu yalnızca `KokoToken` (`Authorization: Bearer koko_...`) ile yetkilendirilir ve tüm araçlar MVC/REST API ile **aynı servisleri** çağırır.

### Sunulan MCP Araçları
- `hizmetleri_listele()` — Aktif hizmetleri (id, ad, süre, ücret) listeler.
- `hayvanlarim()` — Anahtar sahibi üyenin evcil hayvanlarını listeler.
- `uygun_saatler(hizmetId, tarih)` — Belirtilen hizmet ve tarih (`yyyy-MM-dd`) için uygun veterinerleri ve boş saatleri döndürür.
- `asi_takvimi(hayvanAdi)` — Yalnızca çağıran üyenin belirtilen addaki hayvanının geçmiş ve yaklaşan aşılarını döndürür (başkasının hayvanında `"bulunamadı"`).
- `randevu_olustur(hayvanAdi, hizmetId, veterinerId, tarihSaat, sahipNotu?)` — `Bekliyor` durumunda yeni randevu oluşturur; çakışma/kural ihlalinde Türkçe nedenini açıklar.

### 1. MCP Inspector ile Test Etme
1. Uygulamayı HTTP profiliyle başlatın:
   ```bash
   dotnet run --project src/Koko.Web --launch-profile http
   ```
2. Tarayıcıdan üye olarak giriş yapın (örn. `uye1@koko.local` / `sau`), **Profilim → Erişim Anahtarlarım** sayfasından yeni bir anahtar oluşturup kopyalayın.
3. Yeni bir terminalde MCP Inspector'ı çalıştırın:
   ```bash
   npx @modelcontextprotocol/inspector
   ```
4. Inspector arayüzünde:
   - **Transport Type:** `Streamable HTTP`
   - **URL:** `http://localhost:5048/mcp`
   - **Custom Headers:** `Authorization: Bearer <koko_anahtariniz>`
5. **Connect** düğmesine basın, **Tools** sekmesinden 5 aracı görün ve `asi_takvimi` (`hayvanAdi: "Pamuk"` ve `"Maviş"`) ile `uygun_saatler` araçlarını deneyin.

### 2. VS Code Agent Modu ile Test Etme
Proje kökündeki `.vscode/mcp.json` dosyası VS Code için hazırdır (gerçek anahtar içermez; bağlanırken güvenli şifre kutusuyla anahtar ister):
1. Uygulamayı `http://localhost:5048` üzerinde çalıştırın (`dotnet run --project src/Koko.Web --launch-profile http`).
2. VS Code'da **Copilot Chat** panelini açın ve **Agent** moduna geçin.
3. `.vscode/mcp.json` içindeki `koko` sunucusunu başlatın (**Start**); VS Code sizden `koko-token` istediğinde profilinizden kopyaladığınız `koko_...` anahtarını yapıştırın.
4. Örnek sorular:
   - *"Pamuk'un bir sonraki aşısı ne zaman?"* → Tohumlanmış yaklaşan aşı tarihini döndürür.
   - *"Maviş'in aşı takvimi nedir?"* → Başka üyeye ait olduğu için `"bulunamadı"` yanıtını verir.
   - *"Pamuk için yarın uygun bir saate genel muayene randevusu oluştur."* → Önce `hizmetleri_listele` ve `uygun_saatler` çağırır, ardından `randevu_olustur` ile `Bekliyor` durumunda randevu açar (hekim panelinde hemen görünür).

