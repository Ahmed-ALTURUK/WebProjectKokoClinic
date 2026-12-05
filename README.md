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
