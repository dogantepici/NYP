using System;
using System.Collections.Generic;
using System.IO;

public interface IAyarlanabilir
{
    bool Ayarla(int deger);
}

public abstract class Cihaz
{
    public int Kimlik { get; set; }
    public string Ad { get; set; }
    public bool AcikMi { get; private set; }

    public Cihaz(int kimlik, string ad)
    {
        Kimlik = kimlik;
        Ad = ad;
        AcikMi = false;
    }

    public void Ac()
    {
        AcikMi = true;
    }

    public void Kapat()
    {
        AcikMi = false;
    }

    public virtual void BilgileriGoster()
    {
        string durum = AcikMi ? "Açık" : "Kapalı";
        Console.Write($"ID: {Kimlik} | Ad: {Ad} | Durum: {durum}");
    }
}

public class Lamba : Cihaz, IAyarlanabilir
{
    private int parlaklik;

    public int Parlaklik
    {
        get { return parlaklik; }
    }

    public Lamba(int kimlik, string ad) : base(kimlik, ad)
    {
        parlaklik = 50;
    }

    public bool Ayarla(int deger)
    {
        if (deger >= 1 && deger <= 100)
        {
            parlaklik = deger;
            return true;
        }

        Console.WriteLine("Hata: Parlaklık 1 ile 100 arasında olmalıdır! Mevcut değer değiştirilmedi.");
        return false;
    }

    public override void BilgileriGoster()
    {
        base.BilgileriGoster();
        Console.WriteLine($" | Tür: Lamba | Parlaklık: %{Parlaklik}");
    }
}

public class Klima : Cihaz, IAyarlanabilir
{
    private int hedefSicaklik;

    public int HedefSicaklik
    {
        get { return hedefSicaklik; }
    }

    public Klima(int kimlik, string ad) : base(kimlik, ad)
    {
        hedefSicaklik = 24;
    }

    public bool Ayarla(int deger)
    {
        if (deger >= 16 && deger <= 30)
        {
            hedefSicaklik = deger;
            return true;
        }

        Console.WriteLine("Hata: Sıcaklık 16 ile 30 °C arasında olmalıdır! Mevcut değer değiştirilmedi.");
        return false;
    }

    public override void BilgileriGoster()
    {
        base.BilgileriGoster();
        Console.WriteLine($" | Tür: Klima | Hedef Sıcaklık: {HedefSicaklik} °C");
    }
}

public class GuvenlikSistemi : Cihaz
{
    public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad)
    {
    }

    public override void BilgileriGoster()
    {
        base.BilgileriGoster();
        Console.WriteLine(" | Tür: Güvenlik Sistemi");
    }
}

public interface IBildirimServisi
{
    void BildirimGonder(string mesaj);
}

public class KonsolBildirimServisi : IBildirimServisi
{
    public void BildirimGonder(string mesaj)
    {
        Console.WriteLine($"[BİLDİRİM]: {mesaj}");
    }
}

public interface ISenaryo
{
    string Ad { get; }
    void Calistir(List<Cihaz> cihazlar);
}

public class EvdenCikisSenaryosu : ISenaryo
{
    public string Ad => "Evden Çıkış Senaryosu";

    public void Calistir(List<Cihaz> cihazlar)
    {
        foreach (Cihaz cihaz in cihazlar)
        {
            if (cihaz is Lamba || cihaz is Klima)
            {
                cihaz.Kapat();
            }
            else if (cihaz is GuvenlikSistemi)
            {
                cihaz.Ac();
            }
        }
    }
}

public class GeceSenaryosu : ISenaryo
{
    public string Ad => "Gece Senaryosu";

    public void Calistir(List<Cihaz> cihazlar)
    {
        foreach (Cihaz cihaz in cihazlar)
        {
            if (cihaz is Lamba)
            {
                cihaz.Kapat();
            }
            else if (cihaz is Klima klima)
            {
                klima.Ac();
                klima.Ayarla(22);
            }
            else if (cihaz is GuvenlikSistemi)
            {
                cihaz.Ac();
            }
        }
    }
}

public class DosyaKayitServisi
{
    private readonly string dosyaYolu;

    public DosyaKayitServisi(string dosyaYolu = "islem_gecmisi.txt")
    {
        this.dosyaYolu = dosyaYolu;
    }

    public void KayitEkle(string islem)
    {
        try
        {
            string satir = $"[{DateTime.Now:dd.MM.yyyy HH:mm:ss}] {islem}";
            File.AppendAllLines(dosyaYolu, new[] { satir });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Uyarı: İşlem dosyaya kaydedilemedi ({ex.Message}).");
        }
    }

    public void GecmisiGoster()
    {
        Console.WriteLine("\n--- İşlem Geçmişi ---");
        if (!File.Exists(dosyaYolu))
        {
            Console.WriteLine("Henüz kaydedilmiş bir işlem geçmişi bulunmamaktadır.");
            return;
        }

        try
        {
            string[] satirlar = File.ReadAllLines(dosyaYolu);
            if (satirlar.Length == 0)
            {
                Console.WriteLine("Henüz kaydedilmiş bir işlem geçmişi bulunmamaktadır.");
                return;
            }

            foreach (string satir in satirlar)
            {
                Console.WriteLine(satir);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Hata: İşlem geçmişi okunamadı ({ex.Message}).");
        }
    }
}

public class CihazYoneticisi
{
    private readonly List<Cihaz> cihazlar;
    private readonly IBildirimServisi bildirimServisi;
    private readonly DosyaKayitServisi dosyaKayitServisi;

    public CihazYoneticisi(IBildirimServisi bildirimServisi, DosyaKayitServisi dosyaKayitServisi)
    {
        this.bildirimServisi = bildirimServisi;
        this.dosyaKayitServisi = dosyaKayitServisi;
        cihazlar = new List<Cihaz>();
    }

    public Cihaz CihazBul(int kimlik)
    {
        foreach (Cihaz c in cihazlar)
        {
            if (c.Kimlik == kimlik)
                return c;
        }
        return null;
    }

    public void CihazEkle(Cihaz yeniCihaz, bool kayitTut = true)
    {
        if (CihazBul(yeniCihaz.Kimlik) != null)
        {
            Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz zaten mevcut!");
            return;
        }

        cihazlar.Add(yeniCihaz);
        if (kayitTut)
        {
            bildirimServisi.BildirimGonder($"{yeniCihaz.Ad} sisteme eklendi.");
            dosyaKayitServisi.KayitEkle($"Cihaz eklendi -> ID: {yeniCihaz.Kimlik}, Ad: {yeniCihaz.Ad}");
        }
    }

    public void CihazlariListele()
    {
        Console.WriteLine("\n--- Kayıtlı Cihazlar ---");
        if (cihazlar.Count == 0)
        {
            Console.WriteLine("Sistemde kayıtlı cihaz bulunmamaktadır.");
            return;
        }

        foreach (Cihaz cihaz in cihazlar)
        {
            cihaz.BilgileriGoster();
        }
    }

    public void CihazAc(int kimlik)
    {
        Cihaz cihaz = CihazBul(kimlik);
        if (cihaz == null)
        {
            Console.WriteLine("Hata: Belirtilen kimlikte bir cihaz bulunamadı!");
            return;
        }

        cihaz.Ac();
        bildirimServisi.BildirimGonder($"{cihaz.Ad} açıldı.");
        dosyaKayitServisi.KayitEkle($"Cihaz açıldı -> ID: {cihaz.Kimlik}, Ad: {cihaz.Ad}");
    }

    public void CihazKapat(int kimlik)
    {
        Cihaz cihaz = CihazBul(kimlik);
        if (cihaz == null)
        {
            Console.WriteLine("Hata: Belirtilen kimlikte bir cihaz bulunamadı!");
            return;
        }

        cihaz.Kapat();
        bildirimServisi.BildirimGonder($"{cihaz.Ad} kapatıldı.");
        dosyaKayitServisi.KayitEkle($"Cihaz kapatıldı -> ID: {cihaz.Kimlik}, Ad: {cihaz.Ad}");
    }

    public void CihazAyarla(int kimlik, int yeniDeger)
    {
        Cihaz cihaz = CihazBul(kimlik);
        if (cihaz == null)
        {
            Console.WriteLine("Hata: Belirtilen kimlikte bir cihaz bulunamadı!");
            return;
        }

        if (!(cihaz is IAyarlanabilir ayarlanabilirCihaz))
        {
            Console.WriteLine("Hata: Bu cihaz ayarlanabilir değildir!");
            return;
        }

        if (!cihaz.AcikMi)
        {
            Console.WriteLine("Hata: Kapalı bir cihaz ayarlanamaz! Önce cihazı açınız.");
            return;
        }

        if (ayarlanabilirCihaz.Ayarla(yeniDeger))
        {
            bildirimServisi.BildirimGonder($"{cihaz.Ad} yeni değeri {yeniDeger} olarak ayarlandı.");
            dosyaKayitServisi.KayitEkle($"Cihaz ayarlandı -> ID: {cihaz.Kimlik}, Ad: {cihaz.Ad}, Yeni Değer: {yeniDeger}");
        }
    }

    public void SenaryoCalistir(ISenaryo senaryo)
    {
        senaryo.Calistir(cihazlar);
        bildirimServisi.BildirimGonder($"{senaryo.Ad} çalıştırıldı.");
        dosyaKayitServisi.KayitEkle($"Senaryo çalıştırıldı -> {senaryo.Ad}");
    }

    public void IslemGecmisiniGoster()
    {
        dosyaKayitServisi.GecmisiGoster();
    }
}

class Program
{
    static void Main()
    {
        IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
        DosyaKayitServisi dosyaKayitServisi = new DosyaKayitServisi("islem_gecmisi.txt");
        CihazYoneticisi yonetici = new CihazYoneticisi(bildirimServisi, dosyaKayitServisi);

        // Başlangıç cihazları her açılışta geçmiş dosyasına tekrar yazılmasın diye kayitTut: false
        yonetici.CihazEkle(new Lamba(1, "Salon Lambasi"), false);
        yonetici.CihazEkle(new Klima(2, "Salon Klimasi"), false);
        yonetici.CihazEkle(new GuvenlikSistemi(3, "Guvenlik Sistemi"), false);

        List<ISenaryo> senaryolar = new List<ISenaryo>
        {
            new EvdenCikisSenaryosu(),
            new GeceSenaryosu()
        };

        while (true)
        {
            Console.WriteLine("\n--- AKILLI EV CİHAZ YÖNETİMİ (FİNAL SÜRÜM) ---");
            Console.WriteLine("1 - Cihazlari Listele");
            Console.WriteLine("2 - Cihaz Ekle");
            Console.WriteLine("3 - Cihaz Ac");
            Console.WriteLine("4 - Cihaz Kapat");
            Console.WriteLine("5 - Cihaz Ayarla");
            Console.WriteLine("6 - Senaryo Calistir");
            Console.WriteLine("7 - Islem Gecmisini Goster");
            Console.WriteLine("0 - Cikis");
            Console.Write("Seçiminiz: ");
            string secim = Console.ReadLine();

            if (secim == "0") break;

            switch (secim)
            {
                case "1":
                    yonetici.CihazlariListele();
                    break;

                case "2":
                    Console.Write("Cihaz Kimliği (ID): ");
                    if (!int.TryParse(Console.ReadLine(), out int yeniId))
                    {
                        Console.WriteLine("Hata: Geçerli bir sayısal kimlik giriniz.");
                        break;
                    }

                    if (yonetici.CihazBul(yeniId) != null)
                    {
                        Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz zaten mevcut!");
                        break;
                    }

                    Console.Write("Cihaz Adı: ");
                    string yeniAd = Console.ReadLine();

                    Console.Write("Cihaz Türü Seçin (1: Lamba, 2: Klima, 3: Güvenlik Sistemi): ");
                    string turSecim = Console.ReadLine();

                    if (turSecim == "1")
                        yonetici.CihazEkle(new Lamba(yeniId, yeniAd));
                    else if (turSecim == "2")
                        yonetici.CihazEkle(new Klima(yeniId, yeniAd));
                    else if (turSecim == "3")
                        yonetici.CihazEkle(new GuvenlikSistemi(yeniId, yeniAd));
                    else
                        Console.WriteLine("Hata: Geçersiz tür seçimi!");
                    break;

                case "3":
                    Console.Write("Açılacak Cihazın Kimliği (ID): ");
                    if (int.TryParse(Console.ReadLine(), out int acilacakId))
                        yonetici.CihazAc(acilacakId);
                    else
                        Console.WriteLine("Hata: Geçersiz kimlik formatı.");
                    break;

                case "4":
                    Console.Write("Kapatılacak Cihazın Kimliği (ID): ");
                    if (int.TryParse(Console.ReadLine(), out int kapanacakId))
                        yonetici.CihazKapat(kapanacakId);
                    else
                        Console.WriteLine("Hata: Geçersiz kimlik formatı.");
                    break;

                case "5":
                    Console.Write("Ayarlanacak Cihazın Kimliği (ID): ");
                    if (!int.TryParse(Console.ReadLine(), out int ayarId))
                    {
                        Console.WriteLine("Hata: Geçersiz kimlik formatı.");
                        break;
                    }

                    Cihaz hedefCihaz = yonetici.CihazBul(ayarId);
                    if (hedefCihaz == null)
                    {
                        Console.WriteLine("Hata: Belirtilen kimlikte bir cihaz bulunamadı!");
                        break;
                    }

                    if (!(hedefCihaz is IAyarlanabilir))
                    {
                        Console.WriteLine("Hata: Bu cihaz ayarlanabilir değildir!");
                        break;
                    }

                    if (!hedefCihaz.AcikMi)
                    {
                        Console.WriteLine("Hata: Kapalı bir cihaz ayarlanamaz! Önce cihazı açınız.");
                        break;
                    }

                    if (hedefCihaz is Lamba)
                        Console.Write("Yeni Parlaklık Değerini Giriniz (1-100): ");
                    else if (hedefCihaz is Klima)
                        Console.Write("Yeni Hedef Sıcaklık Değerini Giriniz (16-30 °C): ");

                    if (int.TryParse(Console.ReadLine(), out int yeniDeger))
                        yonetici.CihazAyarla(ayarId, yeniDeger);
                    else
                        Console.WriteLine("Hata: Geçerli bir sayısal değer giriniz.");
                    break;

                case "6":
                    Console.WriteLine("\n--- Mevcut Senaryolar ---");
                    for (int i = 0; i < senaryolar.Count; i++)
                    {
                        Console.WriteLine($"{i + 1} - {senaryolar[i].Ad}");
                    }
                    Console.Write("Çalıştırmak istediğiniz senaryoyu seçiniz: ");

                    if (int.TryParse(Console.ReadLine(), out int senaryoSecim) &&
                        senaryoSecim >= 1 && senaryoSecim <= senaryolar.Count)
                    {
                        yonetici.SenaryoCalistir(senaryolar[senaryoSecim - 1]);
                    }
                    else
                    {
                        Console.WriteLine("Hata: Geçersiz senaryo seçimi!");
                    }
                    break;

                case "7":
                    yonetici.IslemGecmisiniGoster();
                    break;

                default:
                    Console.WriteLine("Geçersiz seçim, tekrar deneyin.");
                    break;
            }
        }
    }
}