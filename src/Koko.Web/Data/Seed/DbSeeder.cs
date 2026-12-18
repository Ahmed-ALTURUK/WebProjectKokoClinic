using Koko.Web.Models;
using Koko.Web.Models.Entities;
using Koko.Web.Models.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Koko.Web.Data.Seed;

// Runs at startup. Safe to run many times: each section checks whether data already exists.
public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<AppDbContext>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var config = services.GetRequiredService<IConfiguration>();

        // 1) Schema: SQL Server uses Migrations; SQLite in-memory tests use EnsureCreated.
        if (db.Database.ProviderName?.Contains("SqlServer", StringComparison.OrdinalIgnoreCase) == true)
        {
            await db.Database.MigrateAsync();
        }
        else
        {
            await db.Database.EnsureCreatedAsync();
        }

        // 2) Roles
        foreach (var role in Roles.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        // 3) Admin account (from configuration)
        var adminEmail = config["Seed:AdminEmail"];
        var adminPassword = config["Seed:AdminPassword"];
        if (!string.IsNullOrWhiteSpace(adminEmail) && !string.IsNullOrWhiteSpace(adminPassword))
        {
            await EnsureUserAsync(userManager, adminEmail, adminPassword, "Sistem Yöneticisi", null, Roles.Admin);
        }

        // 4) Clinic info & working hours
        await SeedClinicInfoAsync(db);
        await SeedWorkingHoursAsync(db);

        // 5) Services & specialties
        await SeedServicesAsync(db);
        await SeedSpecialtiesAsync(db);

        // 6) Vets, members, pets, vaccines, appointments & exam notes
        var vetPassword = config["Seed:VetPassword"];
        var memberPassword = config["Seed:MemberPassword"];
        if (!string.IsNullOrWhiteSpace(vetPassword))
        {
            await SeedVeterinariansAsync(db, userManager, vetPassword);
        }

        if (!string.IsNullOrWhiteSpace(memberPassword))
        {
            await SeedMembersPetsAndClinicalHistoryAsync(db, userManager, memberPassword);
        }

        // 7) Public content (blog, FAQ, testimonials, gallery)
        await SeedContentAsync(db);
    }

    private static async Task<ApplicationUser> EnsureUserAsync(
        UserManager<ApplicationUser> userManager,
        string email,
        string password,
        string adSoyad,
        string? telefon,
        string role)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user == null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                AdSoyad = adSoyad,
                Telefon = telefon
            };
            var result = await userManager.CreateAsync(user, password);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Seed user '{email}' could not be created: " + string.Join("; ", result.Errors.Select(e => e.Description)));
            }
        }

        if (!await userManager.IsInRoleAsync(user, role))
        {
            await userManager.AddToRoleAsync(user, role);
        }

        return user;
    }

    private static async Task SeedClinicInfoAsync(AppDbContext db)
    {
        if (await db.KlinikBilgiler.AnyAsync())
        {
            return;
        }

        db.KlinikBilgiler.Add(new KlinikBilgi
        {
            Ad = "KOKO Veteriner Kliniği",
            Adres = "Kemalpaşa Mah. Üniversite Cad. No:42, Serdivan / Sakarya",
            Telefon = "0264 295 00 00",
            AcilTelefon = "0555 295 00 00",
            Eposta = "iletisim@kokoveteriner.local",
            HakkimizdaMetni = "KOKO Veteriner Kliniği, Serdivan / Sakarya'da küçük dostlarınızın sağlığı için koruyucu hekimlik, " +
                              "aşılama, cerrahi operasyonlar, diş sağlığı ve bakım hizmetleri sunan modern bir veteriner kliniğidir."
        });

        await db.SaveChangesAsync();
    }

    private static async Task SeedWorkingHoursAsync(AppDbContext db)
    {
        if (await db.KlinikCalismaSaatleri.AnyAsync())
        {
            return;
        }

        // Mon-Fri 09:00-19:00, Sat 10:00-16:00, Sun closed
        var hours = new[]
        {
            new KlinikCalismaSaati { Gun = DayOfWeek.Monday,    AcilisSaati = new TimeOnly(9, 0),  KapanisSaati = new TimeOnly(19, 0), KapaliMi = false },
            new KlinikCalismaSaati { Gun = DayOfWeek.Tuesday,   AcilisSaati = new TimeOnly(9, 0),  KapanisSaati = new TimeOnly(19, 0), KapaliMi = false },
            new KlinikCalismaSaati { Gun = DayOfWeek.Wednesday, AcilisSaati = new TimeOnly(9, 0),  KapanisSaati = new TimeOnly(19, 0), KapaliMi = false },
            new KlinikCalismaSaati { Gun = DayOfWeek.Thursday,  AcilisSaati = new TimeOnly(9, 0),  KapanisSaati = new TimeOnly(19, 0), KapaliMi = false },
            new KlinikCalismaSaati { Gun = DayOfWeek.Friday,    AcilisSaati = new TimeOnly(9, 0),  KapanisSaati = new TimeOnly(19, 0), KapaliMi = false },
            new KlinikCalismaSaati { Gun = DayOfWeek.Saturday,  AcilisSaati = new TimeOnly(10, 0), KapanisSaati = new TimeOnly(16, 0), KapaliMi = false },
            new KlinikCalismaSaati { Gun = DayOfWeek.Sunday,    AcilisSaati = new TimeOnly(0, 0),  KapanisSaati = new TimeOnly(0, 0),  KapaliMi = true }
        };

        db.KlinikCalismaSaatleri.AddRange(hours);
        await db.SaveChangesAsync();
    }

    private static async Task SeedServicesAsync(AppDbContext db)
    {
        if (await db.Hizmetler.AnyAsync())
        {
            return;
        }

        db.Hizmetler.AddRange(
            new Hizmet
            {
                Ad = "Muayene",
                Aciklama = "Genel fiziksel kontrol, ateş, kalp-akciğer dinlemesi ve temel sağlık değerlendirmesi.",
                SureDakika = 20,
                Ucret = 500m,
                IkonAdi = "stethoscope",
                AktifMi = true
            },
            new Hizmet
            {
                Ad = "Aşı",
                Aciklama = "Kedi ve köpekler için koruyucu karma, kuduz ve iç-dış parazit aşı uygulamaları.",
                SureDakika = 15,
                Ucret = 350m,
                IkonAdi = "syringe",
                AktifMi = true
            },
            new Hizmet
            {
                Ad = "Kısırlaştırma",
                Aciklama = "Steril ameliyathane koşullarında güvenli anestezi ile kısırlaştırma operasyonu.",
                SureDakika = 90,
                Ucret = 3500m,
                IkonAdi = "scissors",
                AktifMi = true
            },
            new Hizmet
            {
                Ad = "Diş Temizliği",
                Aciklama = "Ultrasonik cihazla diş taşı temizliği ve ağız sağlığı bakımı.",
                SureDakika = 45,
                Ucret = 1500m,
                IkonAdi = "tooth",
                AktifMi = true
            },
            new Hizmet
            {
                Ad = "Tıraş ve Bakım",
                Aciklama = "Hijyenik tüy kesimi, tırnak kesimi, kulak temizliği ve banyo bakımı.",
                SureDakika = 60,
                Ucret = 800m,
                IkonAdi = "grooming",
                AktifMi = true
            });

        await db.SaveChangesAsync();
    }

    private static async Task SeedSpecialtiesAsync(AppDbContext db)
    {
        if (await db.UzmanlikAlanlari.AnyAsync())
        {
            return;
        }

        db.UzmanlikAlanlari.AddRange(
            new UzmanlikAlani { Ad = "Küçük Hayvan" },
            new UzmanlikAlani { Ad = "Egzotik Hayvan" },
            new UzmanlikAlani { Ad = "Cerrahi" },
            new UzmanlikAlani { Ad = "Dermatoloji" });

        await db.SaveChangesAsync();
    }

    private static async Task SeedVeterinariansAsync(
        AppDbContext db,
        UserManager<ApplicationUser> userManager,
        string vetPassword)
    {
        if (await db.Veterinerler.AnyAsync())
        {
            return;
        }

        var hizmetler = await db.Hizmetler.ToDictionaryAsync(h => h.Ad);
        var uzmanliklar = await db.UzmanlikAlanlari.ToDictionaryAsync(u => u.Ad);

        var vet1User = await EnsureUserAsync(userManager, "vet1@koko.local", vetPassword, "Dr. Elif Kaya", "0530 111 22 33", Roles.Veteriner);
        var vet2User = await EnsureUserAsync(userManager, "vet2@koko.local", vetPassword, "Dr. Mert Demir", "0530 222 33 44", Roles.Veteriner);
        var vet3User = await EnsureUserAsync(userManager, "vet3@koko.local", vetPassword, "Dr. Zeynep Arslan", "0530 333 44 55", Roles.Veteriner);

        // Availability windows partly differ from clinic hours to demonstrate the intersection rule.
        var vet1 = new Veteriner
        {
            AdSoyad = "Dr. Elif Kaya",
            Unvan = "Başhekim · Cerrahi Uzmanı",
            Biyografi = "10 yılı aşkın deneyimiyle küçük hayvan cerrahisi ve iç hastalıkları alanında hizmet vermektedir.",
            FotografYolu = "/img/vet-1.jpg",
            KullaniciId = vet1User.Id,
            AktifMi = true,
            UzmanlikAlanlari = new List<UzmanlikAlani> { uzmanliklar["Küçük Hayvan"], uzmanliklar["Cerrahi"] },
            Hizmetler = new List<Hizmet> { hizmetler["Muayene"], hizmetler["Aşı"], hizmetler["Kısırlaştırma"], hizmetler["Diş Temizliği"] },
            Musaitlikler = new List<VeterinerMusaitlik>
            {
                // Mon-Fri morning (09-13) and afternoon (14-18); Sat morning (10-14)
                new() { Gun = DayOfWeek.Monday,    BaslangicSaati = new TimeOnly(9, 0),  BitisSaati = new TimeOnly(13, 0) },
                new() { Gun = DayOfWeek.Monday,    BaslangicSaati = new TimeOnly(14, 0), BitisSaati = new TimeOnly(18, 0) },
                new() { Gun = DayOfWeek.Tuesday,   BaslangicSaati = new TimeOnly(9, 0),  BitisSaati = new TimeOnly(13, 0) },
                new() { Gun = DayOfWeek.Tuesday,   BaslangicSaati = new TimeOnly(14, 0), BitisSaati = new TimeOnly(18, 0) },
                new() { Gun = DayOfWeek.Wednesday, BaslangicSaati = new TimeOnly(9, 0),  BitisSaati = new TimeOnly(13, 0) },
                new() { Gun = DayOfWeek.Wednesday, BaslangicSaati = new TimeOnly(14, 0), BitisSaati = new TimeOnly(18, 0) },
                new() { Gun = DayOfWeek.Thursday,  BaslangicSaati = new TimeOnly(9, 0),  BitisSaati = new TimeOnly(13, 0) },
                new() { Gun = DayOfWeek.Thursday,  BaslangicSaati = new TimeOnly(14, 0), BitisSaati = new TimeOnly(18, 0) },
                new() { Gun = DayOfWeek.Friday,    BaslangicSaati = new TimeOnly(9, 0),  BitisSaati = new TimeOnly(13, 0) },
                new() { Gun = DayOfWeek.Friday,    BaslangicSaati = new TimeOnly(14, 0), BitisSaati = new TimeOnly(18, 0) },
                new() { Gun = DayOfWeek.Saturday,  BaslangicSaati = new TimeOnly(10, 0), BitisSaati = new TimeOnly(14, 0) }
            }
        };

        var vet2 = new Veteriner
        {
            AdSoyad = "Dr. Mert Demir",
            Unvan = "Veteriner Hekim · Dermatoloji",
            Biyografi = "Deri hastalıkları, alerji yönetimi, ağız-diş sağlığı ve medikal bakım konularında uzmanlaşmıştır.",
            FotografYolu = "/img/vet-2.jpg",
            KullaniciId = vet2User.Id,
            AktifMi = true,
            UzmanlikAlanlari = new List<UzmanlikAlani> { uzmanliklar["Küçük Hayvan"], uzmanliklar["Dermatoloji"] },
            Hizmetler = new List<Hizmet> { hizmetler["Muayene"], hizmetler["Aşı"], hizmetler["Diş Temizliği"], hizmetler["Tıraş ve Bakım"] },
            Musaitlikler = new List<VeterinerMusaitlik>
            {
                // Starts at 10:00 on weekdays; on Saturday vet window starts 09:00 while clinic opens 10:00 (intersection = 10:00-16:00)
                new() { Gun = DayOfWeek.Monday,   BaslangicSaati = new TimeOnly(10, 0), BitisSaati = new TimeOnly(19, 0) },
                new() { Gun = DayOfWeek.Tuesday,  BaslangicSaati = new TimeOnly(10, 0), BitisSaati = new TimeOnly(19, 0) },
                new() { Gun = DayOfWeek.Thursday, BaslangicSaati = new TimeOnly(10, 0), BitisSaati = new TimeOnly(19, 0) },
                new() { Gun = DayOfWeek.Friday,   BaslangicSaati = new TimeOnly(10, 0), BitisSaati = new TimeOnly(19, 0) },
                new() { Gun = DayOfWeek.Saturday, BaslangicSaati = new TimeOnly(9, 0),  BitisSaati = new TimeOnly(16, 0) }
            }
        };

        var vet3 = new Veteriner
        {
            AdSoyad = "Dr. Zeynep Arslan",
            Unvan = "Veteriner Hekim · Egzotik Dostlar",
            Biyografi = "Kuş, tavşan, hamster gibi egzotik dostların yanı sıra kedi ve köpek koruyucu hekimliği ile ilgilenmektedir.",
            FotografYolu = "/img/vet-3.jpg",
            KullaniciId = vet3User.Id,
            AktifMi = true,
            UzmanlikAlanlari = new List<UzmanlikAlani> { uzmanliklar["Egzotik Hayvan"], uzmanliklar["Küçük Hayvan"] },
            Hizmetler = new List<Hizmet> { hizmetler["Muayene"], hizmetler["Aşı"], hizmetler["Tıraş ve Bakım"] },
            Musaitlikler = new List<VeterinerMusaitlik>
            {
                new() { Gun = DayOfWeek.Monday,    BaslangicSaati = new TimeOnly(9, 0),  BitisSaati = new TimeOnly(17, 0) },
                new() { Gun = DayOfWeek.Tuesday,   BaslangicSaati = new TimeOnly(12, 0), BitisSaati = new TimeOnly(19, 0) },
                new() { Gun = DayOfWeek.Wednesday, BaslangicSaati = new TimeOnly(9, 0),  BitisSaati = new TimeOnly(17, 0) },
                new() { Gun = DayOfWeek.Thursday,  BaslangicSaati = new TimeOnly(12, 0), BitisSaati = new TimeOnly(19, 0) },
                new() { Gun = DayOfWeek.Friday,    BaslangicSaati = new TimeOnly(9, 0),  BitisSaati = new TimeOnly(17, 0) }
            }
        };

        db.Veterinerler.AddRange(vet1, vet2, vet3);
        await db.SaveChangesAsync();
    }

    private static async Task SeedMembersPetsAndClinicalHistoryAsync(
        AppDbContext db,
        UserManager<ApplicationUser> userManager,
        string memberPassword)
    {
        if (await db.EvcilHayvanlar.AnyAsync())
        {
            return;
        }

        var uye1 = await EnsureUserAsync(userManager, "uye1@koko.local", memberPassword, "Ahmet Yılmaz", "0532 100 10 01", Roles.Uye);
        var uye2 = await EnsureUserAsync(userManager, "uye2@koko.local", memberPassword, "Ayşe Çelik", "0533 200 20 02", Roles.Uye);

        var today = DateOnly.FromDateTime(DateTime.Today);

        // Member 1 owns Pamuk (Kedi) and Karabaş (Köpek); Member 2 owns Maviş (Kuş)
        var pamuk = new EvcilHayvan
        {
            Ad = "Pamuk",
            Tur = EvcilHayvanTuru.Kedi,
            Irk = "Tekir",
            DogumTarihi = today.AddYears(-2),
            Kilo = 4.20m,
            FotografYolu = "/img/pet-cat.svg",
            SahipId = uye1.Id
        };

        var karabas = new EvcilHayvan
        {
            Ad = "Karabaş",
            Tur = EvcilHayvanTuru.Kopek,
            Irk = "Golden Retriever",
            DogumTarihi = today.AddYears(-3),
            Kilo = 28.50m,
            FotografYolu = "/img/pet-dog.svg",
            SahipId = uye1.Id
        };

        var mavis = new EvcilHayvan
        {
            Ad = "Maviş",
            Tur = EvcilHayvanTuru.Kus,
            Irk = "Muhabbet Kuşu",
            DogumTarihi = today.AddYears(-1),
            Kilo = 0.04m,
            FotografYolu = "/img/pet-bird.svg",
            SahipId = uye2.Id
        };

        db.EvcilHayvanlar.AddRange(pamuk, karabas, mavis);
        await db.SaveChangesAsync();

        var vets = await db.Veterinerler.OrderBy(v => v.Id).ToListAsync();
        var hizmetler = await db.Hizmetler.ToDictionaryAsync(h => h.Ad);
        if (vets.Count < 3)
        {
            return;
        }

        var vet1 = vets[0];
        var vet2 = vets[1];
        var vet3 = vets[2];

        // Vaccine records: past ones + upcoming SonrakiDozTarihi for Pamuk
        db.AsiKayitlari.AddRange(
            new AsiKaydi
            {
                EvcilHayvanId = pamuk.Id,
                AsiAdi = "Karma Aşı (FVRCP)",
                YapildigiTarih = today.AddDays(-60),
                SonrakiDozTarihi = today.AddDays(14), // upcoming dose for Pamuk
                VeterinerId = vet1.Id,
                Notlar = "İlk doz sorunsuz uygulandı; tekrar dozu planlandı."
            },
            new AsiKaydi
            {
                EvcilHayvanId = pamuk.Id,
                AsiAdi = "Kuduz Aşısı",
                YapildigiTarih = today.AddDays(-180),
                SonrakiDozTarihi = today.AddDays(185),
                VeterinerId = vet1.Id,
                Notlar = "Yıllık koruyucu kuduz aşısı."
            },
            new AsiKaydi
            {
                EvcilHayvanId = karabas.Id,
                AsiAdi = "Karma Aşı (DHPPi-L)",
                YapildigiTarih = today.AddDays(-90),
                SonrakiDozTarihi = today.AddDays(275),
                VeterinerId = vet2.Id,
                Notlar = "Yıllık tekrar dozu uygulandı."
            });

        // Pick past and future working weekdays so appointments always fall on valid open days
        var pastDay1 = FindWeekday(today.AddDays(-10), step: -1, DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Thursday);
        var pastDay2 = FindWeekday(today.AddDays(-4), step: -1, DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Thursday);
        var nextDay1 = FindWeekday(today.AddDays(2), step: 1, DayOfWeek.Monday, DayOfWeek.Wednesday, DayOfWeek.Friday);
        var nextDay2 = FindWeekday(today.AddDays(5), step: 1, DayOfWeek.Tuesday, DayOfWeek.Thursday);

        var muayene = hizmetler["Muayene"];
        var asi = hizmetler["Aşı"];
        var dis = hizmetler["Diş Temizliği"];
        var tiras = hizmetler["Tıraş ve Bakım"];

        // 1) Past Tamamlandi appointment (will get a MuayeneNotu)
        var tamamlananRandevu = CreateRandevu(
            pamuk.Id, muayene, vet1.Id,
            pastDay1.ToDateTime(new TimeOnly(10, 0)),
            RandevuDurumu.Tamamlandi,
            sahipNotu: "Son iki gündür iştahsızlık var.");

        // 2) Past Onaylandi appointment (ready to be completed in Vet panel demo)
        var gecmisOnayliRandevu = CreateRandevu(
            karabas.Id, dis, vet2.Id,
            pastDay2.ToDateTime(new TimeOnly(11, 0)),
            RandevuDurumu.Onaylandi,
            sahipNotu: "Diş taşı kontrolü rica ediyoruz.");

        // 3) Future Onaylandi appointment
        var gelecekOnayliRandevu = CreateRandevu(
            mavis.Id, muayene, vet3.Id,
            nextDay1.ToDateTime(new TimeOnly(10, 0)),
            RandevuDurumu.Onaylandi,
            sahipNotu: "Mevsimsel tüy dökümü kontrolü.");

        // 4) Reddedildi appointment with RedNedeni
        var reddedilenRandevu = CreateRandevu(
            karabas.Id, tiras, vet2.Id,
            pastDay1.ToDateTime(new TimeOnly(15, 0)),
            RandevuDurumu.Reddedildi,
            sahipNotu: "Yaz tıraşı.",
            redNedeni: "Öncesinde eksik parazit uygulaması tamamlanmalıdır.");

        // 5) Future Bekliyor appointments
        var bekleyenRandevu1 = CreateRandevu(
            pamuk.Id, asi, vet1.Id,
            nextDay1.ToDateTime(new TimeOnly(11, 0)),
            RandevuDurumu.Bekliyor,
            sahipNotu: "Karma aşı tekrar dozu.");

        var bekleyenRandevu2 = CreateRandevu(
            karabas.Id, muayene, vet1.Id,
            nextDay2.ToDateTime(new TimeOnly(14, 30)),
            RandevuDurumu.Bekliyor,
            sahipNotu: "Genel kontrol.");

        db.Randevular.AddRange(
            tamamlananRandevu,
            gecmisOnayliRandevu,
            gelecekOnayliRandevu,
            reddedilenRandevu,
            bekleyenRandevu1,
            bekleyenRandevu2);
        await db.SaveChangesAsync();

        // MuayeneNotu for the completed appointment
        db.MuayeneNotlari.Add(new MuayeneNotu
        {
            RandevuId = tamamlananRandevu.Id,
            Bulgular = "Vücut sıcaklığı 38.6°C, mukozalar pembe, hafif halsizlik gözlendi.",
            Tani = "Mevsimsel hafif üst solunum yolu hassasiyeti.",
            Tedavi = "Destekleyici vitamin takviyesi uygulandı ve yaş mama diyeti önerildi.",
            Notlar = "1 hafta sonra kontrol önerildi.",
            Tarih = tamamlananRandevu.Bitis.AddMinutes(10)
        });

        await db.SaveChangesAsync();
    }

    private static Randevu CreateRandevu(
        int evcilHayvanId,
        Hizmet hizmet,
        int veterinerId,
        DateTime baslangic,
        RandevuDurumu durum,
        string? sahipNotu = null,
        string? redNedeni = null)
    {
        return new Randevu
        {
            EvcilHayvanId = evcilHayvanId,
            HizmetId = hizmet.Id,
            VeterinerId = veterinerId,
            Baslangic = baslangic,
            Bitis = baslangic.AddMinutes(hizmet.SureDakika),
            SureDakika = hizmet.SureDakika,
            Ucret = hizmet.Ucret,
            Durum = durum,
            SahipNotu = sahipNotu,
            RedNedeni = redNedeni,
            OlusturmaTarihi = DateTime.Now,
            GuncellemeTarihi = DateTime.Now
        };
    }

    private static DateOnly FindWeekday(DateOnly start, int step, params DayOfWeek[] allowedDays)
    {
        var current = start;
        while (!allowedDays.Contains(current.DayOfWeek))
        {
            current = current.AddDays(step);
        }
        return current;
    }

    private static async Task SeedContentAsync(AppDbContext db)
    {
        var now = DateTime.Now;

        if (!await db.BlogYazilari.AnyAsync())
        {
            db.BlogYazilari.AddRange(
                new BlogYazisi
                {
                    Baslik = "Kedilerde Düzenli Aşı Takviminin Önemi",
                    Ozet = "Evde yaşayan kedilerin bile ölümcül viral hastalıklardan korunması için düzenli aşılama şarttır.",
                    Icerik = "Kediler dışarı çıkmasa bile ayakkabı ve kıyafetlerle taşınabilen virüslere maruz kalabilir. " +
                             "Karma aşı ve kuduz aşısı, dostunuzun bağışıklık sistemini güçlü tutar ve uzun ömürlü olmasını sağlar.",
                    GorselYolu = "/img/blog-1.jpg",
                    YayinTarihi = now.AddDays(-20)
                },
                new BlogYazisi
                {
                    Baslik = "Köpeklerde Diş Taşı ve Ağız Bakımı Rehberi",
                    Ozet = "Ağız kokusu ve diş eti kızarıklığı, evcil dostunuzda diş taşı birikiminin ilk işaretleri olabilir.",
                    Icerik = "Düzenli fırçalama ve yıllık veteriner diş kontrolleri, hem diş kayıplarını hem de diş eti kaynaklı " +
                             "enfeksiyonların iç organlara yayılmasını önler.",
                    GorselYolu = "/img/blog-2.jpg",
                    YayinTarihi = now.AddDays(-10)
                },
                new BlogYazisi
                {
                    Baslik = "Muhabbet Kuşlarında Mevsim Geçişi Bakımı",
                    Ozet = "Ani sıcaklık değişimleri ve hava akımları egzotik kuşlarda solunum yolu sorunlarına yol açabilir.",
                    Icerik = "Kafes konumunun cereyandan uzak tutulması, taze su ve dengeli tohum-sebze beslenmesi mevsim " +
                             "geçişlerinde kuşların direncini korur.",
                    GorselYolu = "/img/blog-3.jpg",
                    YayinTarihi = now.AddDays(-3)
                });
        }

        if (!await db.Sssler.AnyAsync())
        {
            db.Sssler.AddRange(
                new Sss
                {
                    Sira = 1,
                    Soru = "Randevu almadan kliniğe gelebilir miyim?",
                    Cevap = "Acil durumlar dışında bekleme süresi yaşamamanız için web sitemiz üzerinden randevu almanızı öneririz."
                },
                new Sss
                {
                    Sira = 2,
                    Soru = "Kliniğiniz hangi gün ve saatlerde hizmet veriyor?",
                    Cevap = "Hafta içi 09:00–19:00, Cumartesi 10:00–16:00 saatleri arasında açığız. Pazar günleri kliniğimiz kapalıdır."
                },
                new Sss
                {
                    Sira = 3,
                    Soru = "Kısırlaştırma operasyonu öncesi nelere dikkat etmeliyim?",
                    Cevap = "Operasyondan 8–10 saat önce mama kesilmeli; hekiminizin ön muayenede verdiği talimatlara uyulmalıdır."
                },
                new Sss
                {
                    Sira = 4,
                    Soru = "Kuş ve tavşan gibi egzotik hayvanlara bakıyor musunuz?",
                    Cevap = "Evet, egzotik hayvan alanında deneyimli veteriner hekimimiz kuş, tavşan ve kemirgen muayenesi yapmaktadır."
                },
                new Sss
                {
                    Sira = 5,
                    Soru = "Aşı tekrar tarihlerini nereden takip edebilirim?",
                    Cevap = "Üye girişi yaptıktan sonra 'Hayvanlarım' sayfasından geçmiş ve yaklaşan aşı tarihlerini görebilirsiniz."
                });
        }

        if (!await db.MusteriYorumlari.AnyAsync())
        {
            db.MusteriYorumlari.AddRange(
                new MusteriYorumu
                {
                    AdSoyad = "Selin Acar",
                    Yorum = "Kedimiz Pamuk'un muayenesinde çok ilgili ve sabırlıydılar. Klinik tertemiz ve çok düzenli.",
                    Puan = 5,
                    YayindaMi = true
                },
                new MusteriYorumu
                {
                    AdSoyad = "Burak Özkan",
                    Yorum = "Online randevu sistemi sayesinde hiç sıra beklemeden köpeğimizin aşılarını yaptırdık.",
                    Puan = 5,
                    YayindaMi = true
                },
                new MusteriYorumu
                {
                    AdSoyad = "Derya Koç",
                    Yorum = "Muhabbet kuşumuz için egzotik hayvan uzmanı bulmak çok zordu, Dr. Zeynep Hanım harika ilgilendi.",
                    Puan = 5,
                    YayindaMi = true
                },
                new MusteriYorumu
                {
                    AdSoyad = "Emre Şahin",
                    Yorum = "Diş temizliği işlemi öncesi ve sonrası tüm süreci detaylıca anlattılar, gönül rahatlığıyla tavsiye ederim.",
                    Puan = 4,
                    YayindaMi = true
                });
        }

        if (!await db.GaleriFotolar.AnyAsync())
        {
            db.GaleriFotolar.AddRange(
                new GaleriFoto { Sira = 1, Baslik = "Modern Muayene Odamız", GorselYolu = "/img/gallery-1.svg" },
                new GaleriFoto { Sira = 2, Baslik = "Steril Cerrahi Ünitemiz", GorselYolu = "/img/gallery-2.svg" },
                new GaleriFoto { Sira = 3, Baslik = "Aşı ve Koruyucu Hekimlik", GorselYolu = "/img/gallery-3.svg" },
                new GaleriFoto { Sira = 4, Baslik = "Ağız ve Diş Sağlığı Bakımı", GorselYolu = "/img/gallery-4.svg" },
                new GaleriFoto { Sira = 5, Baslik = "Pet Kuaför ve Bakım Alanı", GorselYolu = "/img/gallery-5.svg" },
                new GaleriFoto { Sira = 6, Baslik = "Mutlu Dostlarımız Köşesi", GorselYolu = "/img/gallery-6.svg" });
        }

        await db.SaveChangesAsync();
    }
}
