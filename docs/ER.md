# KOKO Veteriner Kliniği — Veritabanı ER Diyagramı

Aşağıdaki diyagram `AppDbContext` içindeki tüm tabloları, birincil/yabancı anahtarları ve ilişkileri göstermektedir.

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

    IdentityRole {
        string Id PK
        string Name UK
    }

    AspNetUserRoles {
        string UserId FK "PK"
        string RoleId FK "PK"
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

    VeterinerHizmet {
        int VeterinerId FK "PK"
        int HizmetId FK "PK"
    }

    VeterinerUzmanlik {
        int VeterinerId FK "PK"
        int UzmanlikAlaniId FK "PK"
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
        decimal Ucret "decimal(10,2) snapshot"
        int Durum "RandevuDurumu"
        string SahipNotu
        string RedNedeni
        datetime OlusturmaTarihi
        datetime GuncellemeTarihi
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

    BlogYazisi {
        int Id PK
        string Baslik
        string Ozet
        string Icerik
        string GorselYolu
        datetime YayinTarihi
    }

    Sss {
        int Id PK
        string Soru
        string Cevap
        int Sira
    }

    MusteriYorumu {
        int Id PK
        string AdSoyad
        string Yorum
        int Puan "1-5"
        bool YayindaMi
    }

    GaleriFoto {
        int Id PK
        string Baslik
        string GorselYolu
        int Sira
    }

    IletisimMesaji {
        int Id PK
        string AdSoyad
        string Eposta
        string Konu
        string Mesaj
        datetime Tarih
        bool OkunduMu
    }
```

## Önemli Tasarım Kararları
- **Çoka-Çok İlişkiler:** `Veteriner` ile `Hizmet` arasında `VeterinerHizmet`, `Veteriner` ile `UzmanlikAlani` arasında `VeterinerUzmanlik` ara tabloları kullanılır.
- **Randevu Anlık Görüntüsü (Snapshot):** `Randevu` tablosunda `SureDakika` ve `Ucret` alanları `Hizmet` tablosundan kopyalanır; böylece hizmet fiyatı ileride değişse bile geçmiş randevuların ücreti ve süresi bozulmaz.
- **Silme Davranışı (`Restrict`):** Geçmişi korumak için `Randevu`, `MuayeneNotu`, `EvcilHayvan -> ApplicationUser`, `Veteriner -> ApplicationUser` ve `AsiKaydi -> Veteriner` ilişkilerinde kademeli silme (`Cascade`) kapalıdır (`DeleteBehavior.Restrict`). Randevusu olan `Hizmet` veya `Veteriner` silinmez, `AktifMi = false` yapılır.
