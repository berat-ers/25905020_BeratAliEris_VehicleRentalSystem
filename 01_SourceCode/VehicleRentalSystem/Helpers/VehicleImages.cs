namespace VehicleRentalSystem.Helpers;

/// <summary>
/// Araç fotoğraflarını exe içine gömülü kaynaklardan (Images/*.jpg) okur ve bellekte saklar.
/// Fotoğraf bulunamazsa hata vermez, null döndürür (ekranlar boş görüntüyle çalışmaya devam eder).
/// </summary>
public static class VehicleImages
{
    /// <summary>Kullanılabilir fotoğraf anahtarları (dosya adları, uzantısız).</summary>
    public static readonly string[] Keys = { "egea", "doblo", "qashqai", "megane", "clio", "corolla", "togg", "passat" };

    private static readonly Dictionary<string, Image> Cache = new();

    private static string Normalize(string key) => (key ?? "").Trim().ToLowerInvariant();

    /// <summary>Boş anahtar (fotoğrafsız) veya listedeki bir anahtar geçerlidir.</summary>
    public static bool IsValidKey(string key)
    {
        string k = Normalize(key);
        return k.Length == 0 || Array.IndexOf(Keys, k) >= 0;
    }

    public static Image Get(string key)
    {
        string k = Normalize(key);
        if (k.Length == 0) return null;
        if (Cache.TryGetValue(k, out Image cached)) return cached;

        Image img = Load(k);
        Cache[k] = img;
        return img;
    }

    private static Image Load(string key)
    {
        try
        {
            var asm = typeof(VehicleImages).Assembly;
            string file = key + ".jpg";
            string name = asm.GetManifestResourceNames()
                .FirstOrDefault(n => n.EndsWith("." + file, StringComparison.OrdinalIgnoreCase));
            if (name == null) return null;

            using Stream stream = asm.GetManifestResourceStream(name);
            if (stream == null) return null;
            using Image raw = Image.FromStream(stream);
            return new Bitmap(raw); // akıştan bağımsız kopya
        }
        catch
        {
            return null;
        }
    }
}
