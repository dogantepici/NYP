Not: NYP-proje1 klasörü 1. hafta başlangıç projesini içermektedir.
## 3. Hafta - Soruları

### 1. CihazYoneticisi neden oluşturuldu?
Önceki haftalarda `Program` sınıfı hem kullanıcı menüsünü yönetiyor hem de cihaz listesini tutup ekleme, arama, açma, kapatma ve ayarlama işlemlerini gerçekleştiriyordu. `CihazYoneticisi` sınıfı oluşturularak kullanıcı arayüzü (menü) ile iş mantığı (cihaz yönetimi) birbirinden ayrılmış ve kodun okunabilirliği, bakımı ve test edilebilirliği artırılmıştır.

### 2. CihazYoneticisi neden doğrudan KonsolBildirimServisi'ne bağlı değildir?
Doğrudan `KonsolBildirimServisi` sınıfına bağlı olsaydı, ileride sisteme SMS, E-posta veya Mobil Bildirim gibi yeni bir bildirim yöntemi eklenmek istendiğinde `CihazYoneticisi` sınıfının içindeki kodların değiştirilmesi gerekirdi. Bunun yerine `IBildirimServisi` arayüzüne (soyutlamaya) bağlanarak bildirim yönteminin esnek ve değiştirilebilir olması sağlanmıştır.

### 3. Bildirim servisi neden constructor üzerinden verilmektedir?
Bağımlılık Enjeksiyonu (Dependency Injection) uygulamak için bildirim servisi `CihazYoneticisi` içinde `new` anahtar kelimesiyle oluşturulmayıp constructor üzerinden dışarıdan alınmıştır. Bu sayede `CihazYoneticisi` hangi somut bildirim servisinin kullanıldığını bilmek zorunda kalmaz ve dışarıdan istenen herhangi bir `IBildirimServisi` implementasyonu kolayca sisteme entegre edilebilir.

### 4. Kullanılan SOLID prensipleri nelerdir? Kullanım amaçlarını yazınız.
* **S - Tek Sorumluluk Prensibi (Single Responsibility Principle - SRP):** `Program` sınıfı yalnızca menü akışından, `CihazYoneticisi` cihaz işlemlerinden, `KonsolBildirimServisi` bildirim göndermekten ve `Lamba`/`Klima`/`GuvenlikSistemi` sınıfları yalnızca kendi durum ve davranışlarından sorumlu tutularak her sınıfın tek bir değişme nedeni olması amaçlanmıştır.
* **O - Açık/Kapalı Prensibi (Open/Closed Principle - OCP):** Sistem yeni bildirim yöntemleri (örneğin `SmsBildirimServisi`) eklemeye açık, ancak yeni bir bildirim türü eklendiğinde mevcut `CihazYoneticisi` kodunun değiştirilmesine kapalı olacak şekilde tasarlanmıştır.
* **L - Liskov Yerine Geçme Prensibi (Liskov Substitution Principle - LSP):** `Cihaz` taban sınıfından türeyen `Lamba`, `Klima` ve `GuvenlikSistemi` nesneleri, `List<Cihaz>` içerisinde taban sınıfın yerine sorunsuzca kullanılabilmektedir.
* **I - Arayüz Ayrımı Prensibi (Interface Segregation Principle - ISP):** Tüm cihazlara ayarlama özelliği zorlanmamış; yalnızca ayarlanabilir cihazlar (`Lamba`, `Klima`) `IAyarlanabilir` arayüzünü kullanırken, ayarı olmayan `GuvenlikSistemi` bu arayüzden muaf tutulmuştur. Ayrıca bildirim davranışı `IBildirimServisi` olarak ayrılmıştır.
* **D - Bağımlılığın Tersine Çevrilmesi Prensibi (Dependency Inversion Principle - DIP):** Üst seviye modül olan `CihazYoneticisi`, alt seviye somut modül olan `KonsolBildirimServisi` sınıfına değil, her ikisinin de bağlı olduğu `IBildirimServisi` soyutlamasına (interface) bağımlı hale getirilmiştir.


## 4. Hafta - Otomasyon Senaryoları ve Final Sürüm
# Akıllı Ev Cihaz Yönetimi (Final Sürüm)

Nesne Yönelimli Programlama (NYP) dersi kapsamında haftalar içinde geliştirilip birleştirilmiş, C# konsol tabanlı akıllı ev cihaz yönetim sistemidir.

## Özellikler

* **Cihaz Yönetimi:** Sisteme yeni cihaz (Lamba, Klima, Güvenlik Sistemi) ekleme, kayıtlı cihazları listeleme, açma ve kapatma.
* **Cihaz Ayarları:** Ayarlanabilir cihazlar (`IAyarlanabilir`) için durum kontrolü ve sınır denetimi:
  * **Lamba:** Parlaklık ayarı (%1 – %100).
  * **Klima:** Hedef sıcaklık ayarı (16 °C – 30 °C).
  * *Not: Kapalı durumdaki cihazların ayarları güvenlik gereği değiştirilemez.*
* **Otomasyon Senaryoları (`ISenaryo`):**
  * **Evden Çıkış Senaryosu:** Tüm lamba ve klimaları kapatır, güvenlik sistemini aktif hale getirir.
  * **Gece Senaryosu:** Lambaları kapatır, klimayı açıp sıcaklığını 22 °C'ye ayarlar ve güvenlik sistemini devreye alır.
* **Bildirim ve Kalıcı Kayıt (Loglama):** Yapılan her işlem anlık olarak konsolda `[BİLDİRİM]` etiketiyle gösterilir ve tarih/saat damgasıyla `islem_gecmisi.txt` dosyasına kaydedilir.

## Kullanılan NYP (OOP) Prensipleri ve Mimari

| Yapı / Sınıf | Tür | Görevi |
| :--- | :--- | :--- |
| `Cihaz` | `abstract class` | Tüm cihazların ortak özelliklerini (`Kimlik`, `Ad`, `AcikMi`) ve temel metotlarını (`Ac`, `Kapat`, `BilgileriGoster`) barındırır. |
| `Lamba`, `Klima`, `GuvenlikSistemi` | `class` | `Cihaz` sınıfından kalıtım alır ve çok biçimlilik (Polymorphism) ile kendi bilgi çıktılarını özelleştirir. |
| `IAyarlanabilir` | `interface` | Değer ayarı yapılabilen cihazlara (`Lamba`, `Klima`) ortak bir `Ayarla(int deger)` arayüzü kazandırır. |
| `ISenaryo` | `interface` | Farklı otomasyon senaryolarının (`EvdenCikisSenaryosu`, `GeceSenaryosu`) standart bir yapıda çalıştırılmasını sağlar. |
| `IBildirimServisi` | `interface` | Bildirim mekanizmasını ana iş mantığından ayırır (`KonsolBildirimServisi`). |
| `DosyaKayitServisi` | `class` | İşlem geçmişini `islem_gecmisi.txt` dosyasına yazar ve dosyadan okur. |
| `CihazYoneticisi` | `class` | Cihaz listesini, bildirimleri, senaryoları ve dosya kayıtlarını merkezi olarak yönetir. |

## Kurulum ve Çalıştırma

1. Projeyi Visual Studio (veya .NET SDK yüklü herhangi bir ortam) ile açın.
2. `Program.cs` dosyasını derleyip çalıştırın (`F5` veya `dotnet run`).
3. Uygulama açıldığında varsayılan olarak 3 cihaz tanımlı gelir:
   * **ID: 1** – Salon Lambası (Kapalı, Parlaklık: %50)
   * **ID: 2** – Salon Kliması (Kapalı, Hedef Sıcaklık: 24 °C)
   * **ID: 3** – Güvenlik Sistemi (Kapalı)

### Final Test Ekran Görüntüleri
<img width="1360" height="704" alt="Ekran Görüntüsü (10)" src="https://github.com/user-attachments/assets/d2013ab6-9f2c-40ce-8bbd-54d702760b5c" />
<img width="928" height="1068" alt="Ekran Görüntüsü (11)" src="https://github.com/user-attachments/assets/d998aa6d-2fce-4305-847f-536e6c9044c8" />
<img width="900" height="1095" alt="Ekran Görüntüsü (12)" src="https://github.com/user-attachments/assets/f51ead4f-b666-4ffa-bd79-78afd8e9d528" />
<img width="882" height="842" alt="Ekran Görüntüsü (13)" src="https://github.com/user-attachments/assets/087952e1-79f7-4cf9-b8bf-59c34c38613b" />
<img width="1358" height="769" alt="Ekran Görüntüsü (14)" src="https://github.com/user-attachments/assets/72104cb5-615d-4982-8cac-c63659d860b2" />
<img width="1356" height="780" alt="Ekran Görüntüsü (15)" src="https://github.com/user-attachments/assets/4bee9131-12a9-4114-aebb-24204877a480" />








