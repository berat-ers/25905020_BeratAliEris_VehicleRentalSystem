# 🚗 Vehicle Rental Management System (Araç Kiralama Sistemi)

Bu proje, C# ve Nesne Tabanlı Programlama (OOP) prensipleri kullanılarak geliştirilmiş, rent-a-car işletmelerinin araç, müşteri ve kiralama operasyonlarını dijital ortamda yönetmesini sağlayan otomatize edilmiş bir masaüstü yazılımıdır. 

Proje, veritabanı bağımlılığı olmadan bellek (RAM) üzerinde Generic yapılar (`List<T>`) kullanarak veri tutmakta, iş mantığı (Business Logic) denetimleri yapmakta, dinamik fatura hesaplamaları yürütmekte ve işletme istatistiklerini anlık olarak sunmaktadır.

## ⚙️ Kullanılan Teknolojiler ve Geliştirme Ortamı
*   **Programlama Dili:** C# 12.0
*   **Arayüz Teknolojisi:** Windows Forms (WinForms)
*   **Platform / Mimari:** .NET 8.0 (Self-Contained)
*   **IDE:** Microsoft Visual Studio 2022
*   **Versiyon Kontrol Sistemi:** Git & GitHub

## 🧠 OOP (Nesne Tabanlı Programlama) İlkelerinin Uygulanması
Proje, bağımlılıkların en aza indirildiği katmanlı bir yapıda tasarlanmıştır:
*   **Kapsülleme (Encapsulation):** Tüm sınıf özellikleri `private` alanlar olarak korunmuş ve `get/set` property'leri üzerinden veri doğrulaması (örneğin telefon numarası formatı veya negatif fiyat engeli) yapılarak dışarı açılmıştır.
*   **Kalıtım (Inheritance):** `Vehicle` soyut sınıfından `Car`, `SUV` gibi alt sınıflar; `Customer` temel sınıfından `IndividualCustomer` ve `CorporateCustomer` sınıfları türetilerek DRY (Don't Repeat Yourself) prensibi sağlanmıştır.
*   **Çok Biçimlilik (Polymorphism):** Kiralama bedeli hesaplamalarında ve indirim oranlarında (`CalculateRentalPrice` vb.) `virtual` ve `override` metotlar kullanılarak dinamik davranışlar elde edilmiştir.
*   **Soyutlama (Abstraction):** Sadece şablon görevi gören sınıflar `abstract` olarak işaretlenmiş, ortak davranışlar interface (`IRentable`) üzerinden sözleşmeye bağlanmıştır.

## 🚀 Kurulum ve Çalıştırma
Uygulama dış bir veritabanı kurulumu gerektirmez. Self-Contained (kendi içinde çalışabilir) `.exe` dosyası olarak paketlenmiştir.
*   Uygulama ZIP'teki `02_Application/Release/` klasörü içindedir.
*   Çalıştırmak için klasör içindeki **`VehicleRentalSystem.exe` dosyasına çift tıklayın.**

---

## 📸 Ekran Görüntüleri ve Modül Açıklamaları

### 1. Ana Sayfa (Dashboard)
Sistemin genel durumunu özetleyen dinamik kontrol paneli. Toplam araç, müsait araç, kiradaki araç, toplam müşteri, aktif kiralama ve toplam gelir metrikleri bellek üzerindeki listelerden okunarak anlık hesaplanmaktadır.
![Ana Sayfa](03_Report/Screenshots/1.png)

### 2. Araç Kataloğu ve Dinamik Filtreleme
Araçların teknik özellikleri ve kiralama bedelleriyle listelendiği katalog ekranı. Kullanıcı deneyimini hızlandıran, araç kasa tipi (SUV) ve müsaitlik durumuna göre eşzamanlı çalışan filtreleme mekanizması kullanılmıştır.
![Araç Kataloğu](03_Report/Screenshots/2.png)
![Filtreleme](03_Report/Screenshots/3.png)

### 3. Araç Yönetimi (CRUD Modülü) ve Veri Bütünlüğü
Ekle/Sil/Güncelle (CRUD) işlemlerinin yürütüldüğü yönetim ekranı. DataGridView üzerinden seçilen nesne form alanlarına (Data Binding) yansıtılır. Aynı plakanın tekrar girilmesi engellenerek (Data Integrity) sistem bütünlüğü korunur.
![Araç Yönetimi](03_Report/Screenshots/4.png)
![Plaka Hatası](03_Report/Screenshots/5.png)

### 4. Müşteri Yönetimi ve Kapsülleme
Müşteri kayıt ekranında Çok Biçimlilik (Polymorphism) kullanılarak müşteri tipine göre indirim oranları (Kurumsal için %10) belirlenir. Telefon numarası gibi format gerektiren alanlar Encapsulation kuralları ile set bloğunda doğrulanır.
![Müşteri Yönetimi](03_Report/Screenshots/6.png)
![Telefon Hatası](03_Report/Screenshots/7.png)

### 5. Araç Kiralama, Ekstralar ve Promosyonlar
Seçilen müşteri, müsait araç ve ekstra donanımlara (Çocuk koltuğu, Kasko vb.) göre override edilmiş metotlarla anlık fiyat hesaplaması yapılır. Sisteme tanımlı promosyon kodları (örn. ALERS10) toplam faturaya net indirim olarak yansır.
![Kiralama](03_Report/Screenshots/8.png)
![Promosyon](03_Report/Screenshots/9.png)

### 6. Mantıksal Hata Kontrolü (Business Logic)
Kiralama bitiş tarihinin, başlangıç tarihinden öncesine seçilmesi gibi mantıksal hatalar anında yakalanır ve kullanıcı Exception (Hata) mesajıyla uyarılır.
![Tarih Hatası](03_Report/Screenshots/10.png)
![Kiralama Başarılı](03_Report/Screenshots/11.png)

### 7. Araç İade, Gecikme Ücreti ve Makbuz Üretimi
Sadece aktif kiralamaların listelendiği iade ekranı. Teslim tarihi aşıldığında sistem gecikilen gün sayısını tespit ederek günlük ücretin belirli bir oranı kadar ek ceza hesaplar. İade tamamlandığında C# `System.IO` kütüphanesi kullanılarak `.txt` formatında makbuz dökümü otomatik olarak yerel diske kaydedilir.
![Aktif Kiralamalar](03_Report/Screenshots/12.png)
![Gecikme Cezası](03_Report/Screenshots/13.png)
![İade Tamamlandı](03_Report/Screenshots/14.png)
![Makbuz Çıktısı](03_Report/Screenshots/17.png)

### 8. Kiralama Geçmişi (Sistem Logları)
Sistemde gerçekleşen kiralama operasyonlarının (Aktif veya Tamamlandı) kronolojik olarak listelendiği geçmiş izleme modülü.
![Aktif Loglar](03_Report/Screenshots/15.png)
![Tamamlanan Loglar](03_Report/Screenshots/16.png)

### 9. İlişkisel Veri Koruması (Cascade Delete Engeli)
Üzerinde aktif kiralama işlemi bulunan bir aracın veya müşterinin yanlışlıkla silinmesini engelleyerek sistemin hata vermesini ve veri tutarsızlığını önleyen güvenlik mekanizması.
![Veri Koruması](03_Report/Screenshots/18.png)

---

👤 **Geliştirici:** Berat Ali Eriş (25905020)  
🎓 **Ders:** BGY203/YBS223 Nesne Tabanlı Programlama