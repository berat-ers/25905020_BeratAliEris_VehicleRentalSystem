# Alers - Vehicle Rental Management System

- **Geliştirici:** Berat Ali Eriş – 25905020
- **Ders:** BGY203 / YBS223 Nesne Tabanlı Programlama
- **GitHub:** https://github.com/berat-ers/25905020_BeratAliEris_VehicleRentalSystem

## Amaç ve Özellikler
Alers araç kiralama firması için C# / Windows Forms ile geliştirilmiş masaüstü uygulaması:
araç ve müşteri yönetimi (ekle/listele/güncelle/sil), kiralama, iade, dashboard (toplam gelir dahil), kiralama geçmişi ve fotoğraflı araç kataloğu
(arama kutusu, tür/yakıt/vites/fiyat filtreleri ve sıralama; LINQ ile).

## Teknoloji
C# 12, .NET 8 (Windows Forms), Visual Studio 2022

## Çalıştırma
1. `01_SourceCode/VehicleRentalSystem.sln` dosyasını Visual Studio 2022 ile açın.
2. F5 ile çalıştırın (Release çıktısı: `02_Application/Release`).

## Klasör Yapısı
- `Models/`   : Vehicle (abstract), Sedan, Hatchback, Suv, CommercialVehicle, Customer (abstract), IndividualCustomer, CorporateCustomer, Rental, PromoCode, IRentable, IDiscountable, IExtraService, ExtraService (abstract) -> ChildSeat, AdditionalDriver, FullInsurance, GpsNavigation, enum'lar
- `Services/` : RentalService (iş mantığı, List<T> koleksiyonları, makbuz üretimi)
- `Helpers/`  : Validator (girdi doğrulama kuralları), VehicleImages (gömülü fotoğrafları okur)
- `Forms/`    : MainForm ve modül ekranları (Dashboard, Catalog, Vehicle, Customer, Rent, Return, History)
- `Images/`   : Araç fotoğrafları (exe içine gömülü kaynak); `Helpers/VehicleImages.cs` okur

## OOP Özeti
- Kapsülleme: private alanlar + doğrulamalı property'ler
- Kalıtım: Vehicle -> Sedan, Hatchback, Suv, CommercialVehicle; Customer -> IndividualCustomer, CorporateCustomer
- Çok biçimlilik: CalculateRentalPrice override (Sedan: 7+ gün %10 indirim, Hatchback: 5+ gün %5 indirim, SUV: %20 arazi sigortası, Ticari: %10 KDV); müşteri indirimi DiscountRate ile
- Gecikme: iade tarihi bitişten sonraysa gecikilen gün x günlük ücret x %150 ek ücret (Rental.Complete); makbuza işlenir
- Ekstra hizmetler: abstract ExtraService.CalculateCost her hizmette farklı (günlük / tek sefer / 7+ gün indirimli); promosyon kodu IDiscountable uygular; fiyat özeti Rental sınıfıyla hesaplanır
- Soyutlama: abstract Vehicle/Customer + abstract üyeler + IRentable ve IDiscountable interface'leri
- Enum: VehicleStatus, RentalStatus, FuelType, TransmissionType
- System.IO: iade sonrası Receipts klasörüne .txt makbuz

## Girdi Doğrulama Kuralları
- Ad / Soyad: yalnızca harf (2-30 karakter), rakam girilemez
- Telefon: yalnızca rakam, 11 haneli ve 05 ile başlar
- Ehliyet No: 6-12 karakter, harf ve rakam; aynı numara iki müşteriye verilemez
- Plaka: Türkiye plaka biçimi (örn. 34 ABC 123); aynı plaka iki kez eklenemez
- Üretim yılı, günlük ücret (0 < ücret <= 100.000), kapı/koltuk/yük kapasitesi aralık kontrolü
- Kiralama: başlangıç bugünden önce olamaz, bitiş başlangıçtan önce olamaz, en fazla 365 gün
- Beklenmeyen hatalar uygulamayı kapatmaz; kullanıcıya mesaj gösterilir (errors.log'a yazılır)

## Ekran Görüntüleri
Raporda (03_Report) yer almaktadır.
