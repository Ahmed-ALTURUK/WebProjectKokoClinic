namespace Koko.Web.Models;

// Standard service return type (AGENTS.md Rule 3): business errors are returned as enum codes, not exceptions.
public class Result
{
    public bool BasariliMi { get; }
    public Enum? Hata { get; }

    protected Result(bool basariliMi, Enum? hata)
    {
        BasariliMi = basariliMi;
        Hata = hata;
    }

    public static Result Basari() => new(true, null);
    public static Result Basarisiz(Enum hata) => new(false, hata);
}

public class Result<T> : Result
{
    public T? Deger { get; }

    private Result(bool basariliMi, T? deger, Enum? hata) : base(basariliMi, hata)
    {
        Deger = deger;
    }

    public static Result<T> Basari(T deger) => new(true, deger, null);
    public new static Result<T> Basarisiz(Enum hata) => new(false, default, hata);
}
