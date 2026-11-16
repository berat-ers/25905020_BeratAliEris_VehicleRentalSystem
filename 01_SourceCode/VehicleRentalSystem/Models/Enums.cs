namespace VehicleRentalSystem.Models;

// Metin (string) yerine enum kullanarak yazım hatalarını önlüyoruz.
public enum VehicleStatus { Musait, Kirada }
public enum RentalStatus { Aktif, Tamamlandi }
public enum FuelType { Benzin, Dizel, Elektrik, Hibrit }
public enum TransmissionType { Manuel, Otomatik }

// Katalogdaki sıralama seçenekleri (sıra, ComboBox'taki sırayla aynıdır).
public enum VehicleSort { Id, PriceAsc, PriceDesc, Name }
