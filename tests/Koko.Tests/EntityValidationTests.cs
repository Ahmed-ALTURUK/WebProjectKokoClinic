using System.ComponentModel.DataAnnotations;
using System.Globalization;
using Koko.Web.Models.Entities;
using Koko.Web.Models.Enums;

namespace Koko.Tests;

public class EntityValidationTests
{
    [Theory]
    [InlineData("tr")]
    [InlineData("en")]
    [InlineData("ar")]
    public void EvcilHayvan_DecimalRange_Works_In_All_Cultures(string culture)
    {
        var previous = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo(culture);

            var validPet = new EvcilHayvan
            {
                Ad = "Pamuk",
                Tur = EvcilHayvanTuru.Kedi,
                Irk = "Tekir",
                DogumTarihi = new DateOnly(2024, 5, 1),
                Kilo = 4.25m,
                SahipId = "user-1"
            };

            var results = new List<ValidationResult>();
            var isValid = Validator.TryValidateObject(validPet, new ValidationContext(validPet), results, validateAllProperties: true);
            Assert.True(isValid);

            validPet.Kilo = 0m; // below 0.01 min
            results.Clear();
            Assert.False(Validator.TryValidateObject(validPet, new ValidationContext(validPet), results, validateAllProperties: true));
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }

    [Fact]
    public void Hizmet_Duration_And_Price_Ranges_Are_Validated()
    {
        var invalid = new Hizmet
        {
            Ad = "Test",
            Aciklama = "Test aciklama",
            SureDakika = 2, // min is 5
            Ucret = -10m,   // min is 0
            IkonAdi = "paw"
        };

        var results = new List<ValidationResult>();
        var ok = Validator.TryValidateObject(invalid, new ValidationContext(invalid), results, validateAllProperties: true);

        Assert.False(ok);
        Assert.Contains(results, r => r.MemberNames.Contains(nameof(Hizmet.SureDakika)));
        Assert.Contains(results, r => r.MemberNames.Contains(nameof(Hizmet.Ucret)));
    }
}
