# 🚗 Vehicle Rental Management System (Araç Kiralama Yönetim Sistemi)

**BGY203 / YBS223 – Nesne Tabanlı Programlama – Proje Ödevi**

Bu proje, C# ve nesne tabanlı programlama (OOP) ilkeleri kullanılarak geliştirilmiş, Windows Forms tabanlı bir araç kiralama yönetim sistemidir. Araç ve müşteri kayıtlarını tutar, müsait araçları listeler, kiralama ve iade işlemlerini yürütür ve ana ekranda anlık özet bilgileri gösterir. Veritabanı kullanılmaz; tüm kayıtlar uygulama çalıştığı sürece bellekte `List<T>` koleksiyonlarında tutulur.

🔗 **GitHub:** https://github.com/berat-ers/25905020_BeratAliEris_VehicleRentalSystem

## 🎯 Projenin Amacı ve Temel Özellikleri
- **Ana Sayfa (Dashboard):** toplam araç, müsait araç, kiradaki araç, toplam müşteri, aktif kiralama ve toplam gelir (koleksiyonlardan anlık hesaplanır)
- **Araç Kataloğu:** fotoğraflı kartlar; arama, tür, yakıt, vites, azami fiyat, yalnızca müsait ve sıralama filtreleri
- **Araç Yönetimi:** ekleme, listeleme, güncelleme, silme; plaka tekrarı ve kiralama kaydı olan aracın silinmesi engellenir
- **Müşteri Yönetimi:** bireysel ve kurumsal müşteri; zorunlu alan, telefon ve ehliyet doğrulaması; aktif kiralaması olan müşteri silinemez
- **Araç Kiralama:** müşteri ve müsait araç seçimi, tarih kontrolü, ekstra hizmetler, promosyon kodu, anlık fiyat özeti
- **Araç İade:** aktif kiralamalar, gecikme ücreti hesabı, iade sonrası .txt makbuz
- **Kiralama Geçmişi:** aktif ve tamamlanan kayıtların aranıp filtrelenmesi

## ⚙️ Kullanılan Teknolojiler ve Geliştirme Ortamı
- **Dil:** C# 12
- **Arayüz:** Windows Forms (WinForms)
- **Platform:** .NET 8.0 (`net8.0-windows`), self-contained tek dosya exe
- **IDE:** Microsoft Visual Studio 2022
- **Sürüm kontrol:** Git ve GitHub

## 🧠 OOP İlkelerinin Uygulanması
- **Kapsülleme:** alanlar `private`, erişim `Validator` ile doğrulamalı property'ler üzerinden yapılır (ör. günlük ücret sıfırdan büyük olmalıdır). Araç durumu `private set` ile korunur.
- **Kalıtım:** `Vehicle` soyut sınıfından `Sedan`, `Hatchback`, `Suv` ve `CommercialVehicle`; `Customer` soyut sınıfından `IndividualCustomer` ve `CorporateCustomer`; `ExtraService` soyut sınıfından `ChildSeat`, `AdditionalDriver`, `FullInsurance` ve `GpsNavigation` türetilmiştir.
- **Çok biçimlilik:** abstract `CalculateRentalPrice(int days)` her araç türünde farklı override edilir ve `Rental` sınıfında gerçekten kullanılır. Müşteri indirimi (`DiscountRate`) ve ekstra hizmet bedeli (`CalculateCost`) de aynı şekilde çok biçimlidir.
- **Soyutlama:** `Vehicle`, `Customer` ve `ExtraService` abstract sınıfları ile `IRentable`, `IDiscountable` ve `IExtraService` arayüzleri kullanılmıştır.

## 🚀 Projeyi Çalıştırma
**Hazır uygulama:** Exe dosyası boyutu (145 MB) nedeniyle repo içinde değil, GitHub Releases bölümündedir:
https://github.com/berat-ers/25905020_BeratAliEris_VehicleRentalSystem/releases
Ayrıca ALMS ZIP dosyasında `02_Application/Release/VehicleRentalSystem.exe` olarak bulunmaktadır.

**Kaynak koddan:**
1. Visual Studio 2022 (".NET desktop development" iş yükü ile) kurulu olmalıdır.
2. `01_SourceCode/VehicleRentalSystem.sln` dosyasını açın.
3. `F5` ile çalıştırın veya Release için *Build → Publish* kullanın.

## 📁 Klasör / Dosya Yapısı
```
25905020_BeratAliEris_VehicleRentalSystem/
├── 01_SourceCode/
│   ├── VehicleRentalSystem.sln
│   └── VehicleRentalSystem/
│       ├── Forms/      → MainForm ve ekranlar (Dashboard, Catalog, Vehicle, Customer, Rent, Return, History, Ui)
│       ├── Models/     → Vehicle, Sedan, Hatchback, Suv, CommercialVehicle, Customer, IndividualCustomer,
│       │                 CorporateCustomer, Rental, PromoCode, ExtraService ve türevleri, arayüzler, Enums
│       ├── Services/   → RentalService (tüm iş mantığı)
│       ├── Helpers/    → Validator (girdi doğrulama), VehicleImages
│       ├── Images/     → Araç fotoğrafları (exe içine gömülür)
│       └── Program.cs
├── 02_Application/Release/VehicleRentalSystem.exe
├── 03_Report/          → Proje_Raporu.docx ve Screenshots/
├── 04_GitHub/README.md
└── README.md
```

## 📸 Ekran Görüntüleri
Ekran görüntüleri `03_Report/Screenshots/` klasöründedir ve açıklamalarıyla birlikte `03_Report/Proje_Raporu.docx` içinde yer alır.

| Ana Sayfa | Araç Kataloğu |
|---|---|
| ![Ana Sayfa](03_Report/Screenshots/1.png) | ![Katalog](03_Report/Screenshots/2.png) |
| **Araç Yönetimi** | **Kiralama** |
| ![Araç Yönetimi](03_Report/Screenshots/4.png) | ![Kiralama](03_Report/Screenshots/8.png) |
| **Araç İade ve Gecikme** | **Kiralama Geçmişi** |
| ![İade](03_Report/Screenshots/13.png) | ![Geçmiş](03_Report/Screenshots/15.png) |

---
👤 **Geliştirici:** Berat Ali Eriş – 25905020
🎓 **Ders:** BGY203 / YBS223 Nesne Tabanlı Programlama – Dr. Öğr. Üyesi Tohid YOUSEFİ
