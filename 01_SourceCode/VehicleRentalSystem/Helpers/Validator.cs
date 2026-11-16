using System.Text.RegularExpressions;

namespace VehicleRentalSystem.Helpers;

/// <summary>
/// Tüm girdi doğrulamaları tek yerde. XxxError metotları hata mesajı döndürür (geçerliyse null).
/// Hem model property'leri hem de formlardaki canlı uyarılar aynı kuralları kullanır.
/// </summary>
public static class Validator
{
    private static readonly Regex PlateRegex =
        new(@"^(0[1-9]|[1-7][0-9]|8[01])\s*([A-Z]{1,3})\s*([0-9]{2,4})$");

    /// <summary>Hata mesajı varsa ArgumentException fırlatır.</summary>
    public static void Check(string error)
    {
        if (error != null) throw new ArgumentException(error);
    }

    private static bool IsDigit(char c) => c >= '0' && c <= '9';
    private static bool IsAsciiLetterOrDigit(char c) => IsDigit(c) || (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z');

    public static string NameError(string value, string field)
    {
        string v = (value ?? "").Trim();
        if (v.Length == 0) return $"{field} boş bırakılamaz.";
        if (v.Length < 2 || v.Length > 30) return $"{field} 2 ile 30 karakter arasında olmalıdır.";
        if (!v.All(c => char.IsLetter(c) || c == ' ' || c == '\'' || c == '-'))
            return $"{field} yalnızca harflerden oluşmalıdır (rakam veya özel karakter girilemez).";
        return null;
    }

    public static string NormalizePhone(string value) =>
        new string((value ?? "").Where(c => IsDigit(c)).ToArray());

    public static string PhoneError(string value)
    {
        string v = (value ?? "").Trim();
        if (v.Length == 0) return "Telefon boş bırakılamaz.";
        if (!v.All(c => IsDigit(c) || c == ' '))
            return "Telefon yalnızca rakamlardan oluşmalıdır (harf veya özel karakter girilemez).";
        string d = NormalizePhone(v);
        if (d.Length != 11 || !d.StartsWith("05"))
            return "Telefon 11 haneli olmalı ve 05 ile başlamalıdır (örn. 05301112233).";
        return null;
    }

    public static string LicenseError(string value)
    {
        string v = (value ?? "").Trim();
        if (v.Length == 0) return "Ehliyet numarası boş bırakılamaz.";
        if (v.Length < 6 || v.Length > 12 || !v.All(c => IsAsciiLetterOrDigit(c)))
            return "Ehliyet numarası 6-12 karakter olmalı ve yalnızca harf (A-Z) ile rakam içermelidir.";
        return null;
    }

    public static string PlateError(string value)
    {
        string v = (value ?? "").Trim().ToUpperInvariant();
        if (v.Length == 0) return "Plaka boş olamaz.";
        if (!PlateRegex.IsMatch(v))
            return "Plaka geçersiz. Örnek: 34 ABC 123 (il kodu 01-81, 1-3 harf, 2-4 rakam).";
        return null;
    }

    /// <summary>Plakayı "34 ABC 123" biçimine getirir.</summary>
    public static string NormalizePlate(string value)
    {
        var m = PlateRegex.Match((value ?? "").Trim().ToUpperInvariant());
        return $"{m.Groups[1].Value} {m.Groups[2].Value} {m.Groups[3].Value}";
    }

    /// <summary>Marka/model gibi serbest metinler.</summary>
    public static string TextError(string value, string field, bool needLetter = false)
    {
        string v = (value ?? "").Trim();
        if (v.Length == 0) return $"{field} boş bırakılamaz.";
        if (v.Length > 30) return $"{field} en fazla 30 karakter olabilir.";
        if (needLetter && !v.Any(c => char.IsLetter(c))) return $"{field} en az bir harf içermelidir.";
        if (!v.All(c => char.IsLetterOrDigit(c) || c == ' ' || c == '-' || c == '.'))
            return $"{field} yalnızca harf, rakam, boşluk, - ve . içerebilir.";
        return null;
    }

    public static string CompanyError(string value)
    {
        string v = (value ?? "").Trim();
        if (v.Length == 0) return "Firma adı boş bırakılamaz.";
        if (v.Length < 2 || v.Length > 60) return "Firma adı 2 ile 60 karakter arasında olmalıdır.";
        if (!v.Any(c => char.IsLetter(c))) return "Firma adı en az bir harf içermelidir.";
        if (!v.All(c => char.IsLetterOrDigit(c) || " .,&'-".IndexOf(c) >= 0))
            return "Firma adında geçersiz karakter var.";
        return null;
    }

    public static string YearError(int year) =>
        (year < 1980 || year > DateTime.Now.Year + 1)
            ? $"Üretim yılı 1980 ile {DateTime.Now.Year + 1} arasında olmalıdır."
            : null;

    public static string PriceError(decimal price) =>
        price <= 0 ? "Günlük kira ücreti sıfırdan büyük olmalıdır."
        : price > 100000 ? "Günlük kira ücreti en fazla 100.000 TL olabilir."
        : null;
}
