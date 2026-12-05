using System.Globalization;
using System.Reflection;
using System.Resources;
using Koko.Web;
using Koko.Web.Controllers;
using Koko.Web.Localization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Localization;

namespace Koko.Tests;

public class LocalizationTests
{
    private static ResourceManager GetResourceManager() =>
        new("Koko.Web.Localization.Resources.SharedResource", typeof(SharedResource).Assembly);

    [Theory]
    [InlineData("tr", "Ana Sayfa")]
    [InlineData("en", "Home")]
    [InlineData("ar", "الرئيسية")]
    public void Resource_Returns_Text_For_Each_Culture(string culture, string expected)
    {
        var text = GetResourceManager().GetString("Nav_Home", new CultureInfo(culture));
        Assert.Equal(expected, text);
    }

    [Fact]
    public void All_Cultures_Have_The_Same_Keys()
    {
        var manager = GetResourceManager();
        // tryParents:false -> only the keys that are really in that language's own file.
        var keys = (string culture) => manager.GetResourceSet(new CultureInfo(culture), true, false)!
            .Cast<System.Collections.DictionaryEntry>().Select(e => (string)e.Key).OrderBy(k => k).ToList();

        var en = keys("en");
        var ar = keys("ar");
        var tr = manager.GetResourceSet(CultureInfo.InvariantCulture, true, false)!
            .Cast<System.Collections.DictionaryEntry>().Select(e => (string)e.Key).OrderBy(k => k).ToList();

        Assert.NotEmpty(tr);
        Assert.Equal(tr, en);
        Assert.Equal(tr, ar);
    }

    [Theory]
    [InlineData("en", "en")]
    [InlineData("ar", "ar")]
    [InlineData("fr", "tr")] // unsupported culture falls back to Turkish
    public void Language_Set_Writes_Cookie(string requested, string expectedCulture)
    {
        var controller = CreateLanguageController(out var httpContext);

        controller.Set(requested, null);

        var setCookie = httpContext.Response.Headers.SetCookie.ToString();
        Assert.Contains($"c%3D{expectedCulture}%7Cuic%3D{expectedCulture}", setCookie);
    }

    [Fact]
    public void Language_Set_Redirects_To_Local_Url()
    {
        var controller = CreateLanguageController(out _);
        var result = controller.Set("en", "/Home/Privacy");
        var redirect = Assert.IsType<LocalRedirectResult>(result);
        Assert.Equal("/Home/Privacy", redirect.Url);
    }

    [Fact]
    public void Language_Set_Ignores_External_Url()
    {
        var controller = CreateLanguageController(out _);
        var result = controller.Set("en", "https://evil.example.com");
        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirect.ActionName);
    }

    private enum TestAnimal { Kedi, Bilinmeyen }

    private class FakeLocalizer : IStringLocalizer
    {
        public LocalizedString this[string name] =>
            name == "TestAnimal_Kedi" ? new(name, "Cat", false) : new(name, name, true);
        public LocalizedString this[string name, params object[] arguments] => this[name];
        public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures) => [];
    }

    [Fact]
    public void Enum_ToDisplayName_Uses_Localizer_Or_Falls_Back()
    {
        var localizer = new FakeLocalizer();
        Assert.Equal("Cat", TestAnimal.Kedi.ToDisplayName(localizer));
        Assert.Equal("Bilinmeyen", TestAnimal.Bilinmeyen.ToDisplayName(localizer));
    }

    private static LanguageController CreateLanguageController(out DefaultHttpContext httpContext)
    {
        httpContext = new DefaultHttpContext();
        var controller = new LanguageController
        {
            ControllerContext = new ControllerContext { HttpContext = httpContext }
        };
        controller.Url = new UrlHelper(new ActionContext(httpContext, new RouteData(), new ActionDescriptor()));
        return controller;
    }
}
