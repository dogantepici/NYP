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