# 🚗 Araç Kiralama Yönetim Sistemi – Windows Forms (C#)

**Vehicle Rental Management System** · BGY203 / YBS223 Nesne Tabanlı Programlama Proje Ödevi

<p align="center">
  <img src="03_Report/Screenshots/1.png" alt="Ana Sayfa" width="85%">
</p>

Bu projede, kurgusal bir araç kiralama şirketi olan **ALERS Car Rental** için masaüstü bir yönetim sistemi geliştirilmiştir. Uygulama; araç ve müşteri kayıtlarını tutar, müsait araçları listeler, kiralama ve iade işlemlerini yürütür ve ana ekranda anlık özet bilgileri gösterir. Projenin asıl odağı, bu işlemlerin **kapsülleme, kalıtım, çok biçimlilik ve soyutlama** ilkelerine uygun bir sınıf tasarımıyla yapılmasıdır.

🔗 **GitHub:** https://github.com/berat-ers/25905020_BeratAliEris_VehicleRentalSystem
📦 **Hazır uygulama (exe):** [Releases](https://github.com/berat-ers/25905020_BeratAliEris_VehicleRentalSystem/releases)

---

## 📌 Kullanılan Teknolojiler

| Başlık | Açıklama |
|---|---|
| Dil | C# 12 |
| Platform | .NET 8 (`net8.0-windows`) |
| Arayüz | Windows Forms (WinForms) |
| IDE | Microsoft Visual Studio 2022 |
| Veri saklama | Bellekte `List<T>` koleksiyonları (veritabanı yok) |
| Diğer | LINQ, `System.IO` (makbuz), `Regex` (plaka doğrulama) |
| Sürüm kontrol | Git ve GitHub |

#### ❓ Kısaltmalar
- **EF:** *Extra Feature*, şartnamede istenmeyen, ek olarak geliştirilmiş özellikler.

---

## 📌 Temel Özellikler

- 🏠 **Ana Sayfa (Dashboard):** toplam araç, müsait araç, kiradaki araç, toplam müşteri, aktif kiralama ve toplam gelir. Değerler sabit değildir, koleksiyonlardan anlık hesaplanır.
- 🚙 **Araç Kataloğu (EF):** fotoğraflı araç kartları, çoklu filtreleme ve sıralama.
- 🛠️ **Araç Yönetimi:** ekleme, listeleme, güncelleme, silme.
- 👥 **Müşteri Yönetimi:** bireysel ve kurumsal müşteri ekleme, listeleme, güncelleme, silme.
- 📝 **Araç Kiralama:** müşteri ve müsait araç seçimi, tarih kontrolü, anlık ücret hesabı.
- 🔁 **Araç İade:** aktif kiralamaları listeleme, iade tamamlama, araç durumunu güncelleme.
- 🎁 **Ekstra hizmetler, promosyon kodu, kurumsal indirim, gecikme ücreti ve .txt makbuz (EF).**
- 📜 **Kiralama Geçmişi (EF):** aktif ve tamamlanan tüm kiralamaları arama ve filtreleme.

### 🚙 Araç ve Müşteri Türleri
- **Araç türleri:** Sedan, Hatchback, SUV, Ticari. Her tür kendi ücret kuralını uygular (çok biçimlilik).
- **Müşteri türleri:** Bireysel (indirim yok), Kurumsal (firma adı + %10 indirim).
- **Ekstra hizmetler:** Çocuk koltuğu, Ek sürücü, Tam kasko, Navigasyon.
- **Promosyon kodları:** `ALERS10` (%10), `HOSGELDIN` (%15), `OGRENCI` (%5).

---

## 🧠 OOP İlkelerinin Uygulanması

| İlke | Projedeki karşılığı |
|---|---|
| **Kapsülleme** | Alanlar `private`; erişim doğrulamalı property'lerle yapılır (ör. günlük ücret > 0). Araç durumu `private set` ile korunur, yalnızca `MarkRented()` ve `MarkReturned()` ile değişir. |
| **Kalıtım** | `Vehicle` → `Sedan`, `Hatchback`, `Suv`, `CommercialVehicle` · `Customer` → `IndividualCustomer`, `CorporateCustomer` · `ExtraService` → `ChildSeat`, `AdditionalDriver`, `FullInsurance`, `GpsNavigation` |
| **Çok biçimlilik** | `CalculateRentalPrice(int days)` her araç türünde farklı `override` edilir ve `Rental` içinde gerçekten kullanılır. `DiscountRate` (müşteri) ve `CalculateCost` (ekstra hizmet) de aynı şekilde çok biçimlidir. |
| **Soyutlama** | `Vehicle`, `Customer`, `ExtraService` abstract sınıfları; `IRentable`, `IDiscountable`, `IExtraService` arayüzleri. |

### 🧩 Sınıf Diyagramı

```mermaid
classDiagram
    class IRentable { <<interface>> }
    class IDiscountable { <<interface>> }
    class IExtraService { <<interface>> }
    class Vehicle { <<abstract>> +CalculateRentalPrice(days)* }
    class Customer { <<abstract>> +DiscountRate* }
    class ExtraService { <<abstract>> +CalculateCost(days)* }
    IRentable <|.. Vehicle
    IDiscountable <|.. Customer
    IDiscountable <|.. PromoCode
    IExtraService <|.. ExtraService
    Vehicle <|-- Sedan
    Vehicle <|-- Hatchback
    Vehicle <|-- Suv
    Vehicle <|-- CommercialVehicle
    Customer <|-- IndividualCustomer
    Customer <|-- CorporateCustomer
    ExtraService <|-- ChildSeat
    ExtraService <|-- AdditionalDriver
    ExtraService <|-- FullInsurance
    ExtraService <|-- GpsNavigation
    Rental --> Vehicle
    Rental --> Customer
    Rental --> ExtraService
    Rental --> PromoCode
    RentalService o-- Vehicle
    RentalService o-- Customer
    RentalService o-- Rental
```

### 💰 Araç Türüne Göre Ücret Hesabı (Polimorfizm)

| Araç türü | `CalculateRentalPrice` davranışı |
|---|---|
| Sedan | Günlük ücret × gün. 7 gün ve üzeri kiralamada %10 indirim |
| Hatchback | Günlük ücret × gün. 5 gün ve üzeri kiralamada %5 indirim |
| SUV | Günlük ücrete %20 arazi sigortası eklenir |
| Ticari | Ücrete %10 KDV eklenir |

---

## ⚙️ Nasıl Çalışır?

Uygulama açıldığında sol menüden tüm modüllere erişilir: **Ana Sayfa, Araç Kataloğu, Araç Yönetimi, Müşteri Yönetimi, Araç Kiralama, Araç İade, Kiralama Geçmişi.** Her ekrandan tek tıkla ana sayfaya dönülebilir.

# 🏠 Ana Sayfa

Altı özet kartı koleksiyonlardan hesaplanır ve her işlemden sonra güncellenir.

![Ana Sayfa](03_Report/Screenshots/1.png)

---

# 🚙 Araç Kataloğu

- 1️⃣ Araçlar fotoğraflı kartlarla listelenir.
- 2️⃣ Arama kutusu, tür, yakıt, vites ve azami günlük ücret ile filtrelenir.
- 3️⃣ **Sadece müsait** kutusu ve sıralama seçenekleri kullanılabilir.
- 4️⃣ Karttaki `Kirala` düğmesi, aracı seçili halde kiralama ekranını açar.

![Katalog](03_Report/Screenshots/2.png)
![Katalog filtre](03_Report/Screenshots/3.png)

---

# 🛠️ Araç Yönetimi

- 1️⃣ Tür, plaka, marka, model, yıl, günlük ücret, yakıt, vites ve türe özgü bilgiler girilir.
- 2️⃣ `Ekle` düğmesi ile araç kaydedilir.
- 3️⃣ Tablodan bir araç seçilince bilgileri forma gelir, `Güncelle` ile değiştirilir.
- 4️⃣ `Sil` ile araç silinir.

![Araç Yönetimi](03_Report/Screenshots/4.png)

### 🛡️ Doğrulama ve korumalar
- Aynı plaka ikinci kez eklenemez.
- **Kiralama kaydı olan araç silinemez.**

![Plaka tekrarı](03_Report/Screenshots/5.png)
![Silme engeli](03_Report/Screenshots/17.png)

---

# 👥 Müşteri Yönetimi

- 1️⃣ Müşteri türü (Bireysel / Kurumsal) seçilir. Kurumsalda firma adı da girilir.
- 2️⃣ Ad, soyad, telefon ve ehliyet numarası girilir. `Ekle` ile kayıt oluşur.
- 3️⃣ Seçilen müşteri `Güncelle` ile değiştirilir veya `Sil` ile silinir.

![Müşteri Yönetimi](03_Report/Screenshots/6.png)

### 🛡️ Doğrulama ve korumalar
- Zorunlu alanlar boş bırakılamaz.
- Telefon (05 ile başlayan 11 hane) ve ehliyet formatı kontrol edilir.
- **Aktif kiralaması olan müşteri silinemez.**

![Telefon hatası](03_Report/Screenshots/7.png)

---

# 📝 Araç Kiralama

- 1️⃣ Kayıtlı müşteri seçilir.
- 2️⃣ **Yalnızca müsait** araçlar listelenir, biri seçilir.
- 3️⃣ Başlangıç ve bitiş tarihi seçilir. Bitiş tarihi başlangıçtan önce olamaz.
- 4️⃣ İsteğe bağlı ekstra hizmetler işaretlenir ve promosyon kodu girilir.
- 5️⃣ Gün sayısı ve ücret dökümü anlık güncellenir.
- 6️⃣ `Kirala` düğmesi ile kayıt oluşur ve araç **Kirada** durumuna geçer.

![Kiralama](03_Report/Screenshots/8.png)
![Promosyon](03_Report/Screenshots/9.png)
![Geçersiz tarih](03_Report/Screenshots/10.png)
![Kiralama başarılı](03_Report/Screenshots/11.png)

---

# 🔁 Araç İade

- 1️⃣ Yalnızca **aktif** kiralamalar listelenir.
- 2️⃣ Kayıt seçilir ve iade tarihi belirlenir.
- 3️⃣ `İadeyi Tamamla` ile kiralama **Tamamlandı**, araç tekrar **Müsait** olur.
- 4️⃣ Bitiş tarihinden sonra yapılan iadede **gecikme ücreti** (gecikilen gün × günlük ücret × %150) eklenir.
- 5️⃣ İade sonrası `Receipts` klasöründe otomatik bir **.txt makbuz** oluşur.

![İade](03_Report/Screenshots/12.png)
![Gecikme ücreti](03_Report/Screenshots/13.png)
![Makbuz](03_Report/Screenshots/16.png)

---

# 📜 Kiralama Geçmişi

Tüm kiralamalar (aktif ve tamamlanan) müşteri, plaka, marka, model ve duruma göre aranıp filtrelenebilir.

![Geçmiş aktif](03_Report/Screenshots/14.png)
![Geçmiş tamamlanan](03_Report/Screenshots/15.png)

---

## ⚠️ Hata Yönetimi

- Tüm kullanıcı girdileri `Validator` sınıfında doğrulanır; hatalı girişte `MessageBox` ile anlaşılır mesaj gösterilir.
- İş kuralları ihlal edildiğinde `RentalService` istisna fırlatır, formlarda `try-catch` ile yakalanır.
- Beklenmeyen hatalar `Program.cs` içinde yakalanır, uygulama kapanmaz ve hata `errors.log` dosyasına yazılır.

---

## 🚀 Projeyi Çalıştırma

**Hazır uygulama:** Exe dosyası boyutu (yaklaşık 145 MB) nedeniyle repo içinde değildir, [GitHub Releases](https://github.com/berat-ers/25905020_BeratAliEris_VehicleRentalSystem/releases) bölümündedir. İndirip çift tıklamanız yeterlidir (kurulum gerekmez). Ödev teslim ZIP dosyasında ayrıca `02_Application/Release/VehicleRentalSystem.exe` olarak bulunur.

**Kaynak koddan:**
1. Visual Studio 2022 (".NET masaüstü geliştirme" iş yükü ile) kurulu olmalıdır.
2. `01_SourceCode/VehicleRentalSystem.sln` dosyasını açın.
3. `F5` ile çalıştırın.

---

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
├── 02_Application/Release/   → Exe (Releases bölümünde de mevcut)
├── 03_Report/                → Proje_Raporu.docx ve Screenshots/
├── 04_GitHub/README.md
└── README.md
```

---

## 📄 Proje Raporu

Sınıf yapısı, OOP ilkeleri, test senaryoları ve ekran görüntüleri için: [`03_Report/Proje_Raporu.docx`](03_Report/Proje_Raporu.docx)

---

👤 **Geliştirici:** Berat Ali Eriş · **Okul No:** 25905020
🎓 **Ders:** BGY203 / YBS223 Nesne Tabanlı Programlama
👨‍🏫 **Öğretim Elemanı:** Dr. Öğr. Üyesi Tohid YOUSEFİ
📅 **Dönem:** Güz 2026
