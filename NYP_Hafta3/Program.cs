using System;
using System.Collections.Generic;

public interface IAyarlanabilir
{
    void Ayarla(int deger);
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

    public void Ayarla(int deger)
    {
        if (deger >= 1 && deger <= 100)
        {
            parlaklik = deger;
        }
        else
        {
            Console.WriteLine("Hata: Parlaklık 1 ile 100 arasında olmalıdır! Mevcut değer değiştirilmedi.");
        }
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

    public void Ayarla(int deger)
    {
        if (deger >= 16 && deger <= 30)
        {
            hedefSicaklik = deger;
        }
        else
        {
            Console.WriteLine("Hata: Sıcaklık 16 ile 30 °C arasında olmalıdır! Mevcut değer değiştirilmedi.");
        }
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
        string durum = AcikMi ? "Açık" : "Kapalı";
        Console.WriteLine($"ID: {Kimlik} | Ad: {Ad} | Tür: Güvenlik Sistemi | Durum: {durum}");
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

public class CihazYoneticisi
{
    private List<Cihaz> cihazlar;
    private readonly IBildirimServisi bildirimServisi;

    public CihazYoneticisi(IBildirimServisi bildirimServisi)
    {
        this.bildirimServisi = bildirimServisi;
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
    public void CihazEkle(Cihaz yeniCihaz)
    {
        if (CihazBul(yeniCihaz.Kimlik) != null)
        {
            Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz zaten mevcut!");
            return;
        }

        cihazlar.Add(yeniCihaz);
     
        bildirimServisi.BildirimGonder($"{yeniCihaz.Ad} sisteme eklendi.");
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
        bildirimServisi.BildirimGonder($"{cihaz.Ad} acildi.");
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
        bildirimServisi.BildirimGonder($"{cihaz.Ad} kapatildi.");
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

     
        if (cihaz is Lamba lamba)
        {
            int eskiDeger = lamba.Parlaklik;
            ayarlanabilirCihaz.Ayarla(yeniDeger);
            if (lamba.Parlaklik != eskiDeger || yeniDeger == eskiDeger)
            {
                if (yeniDeger >= 1 && yeniDeger <= 100)
                {
                    bildirimServisi.BildirimGonder($"{lamba.Ad} parlakligi %{lamba.Parlaklik} olarak ayarlandi.");
                }
            }
        }
        else if (cihaz is Klima klima)
        {
            int eskiDeger = klima.HedefSicaklik;
            ayarlanabilirCihaz.Ayarla(yeniDeger);
            if (klima.HedefSicaklik != eskiDeger || yeniDeger == eskiDeger)
            {
                if (yeniDeger >= 16 && yeniDeger <= 30)
                {
                    bildirimServisi.BildirimGonder($"{klima.Ad} {klima.HedefSicaklik} dereceye ayarlandi.");
                }
            }
        }
    }
}



class Program
{
    static void Main()
    {
       
        IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
        CihazYoneticisi yonetici = new CihazYoneticisi(bildirimServisi);

       
        yonetici.CihazEkle(new Lamba(1, "Salon Lambasi"));
        yonetici.CihazEkle(new Klima(2, "Salon Klimasi"));
        yonetici.CihazEkle(new GuvenlikSistemi(3, "Guvenlik Sistemi"));

        while (true)
        {
            Console.WriteLine("\n--- AKILLI EV CİHAZ YÖNETİMİ (3. HAFTA) ---");
            Console.WriteLine("1. Cihazları Listele");
            Console.WriteLine("2. Yeni Cihaz Ekle");
            Console.WriteLine("3. Cihaz Aç");
            Console.WriteLine("4. Cihaz Kapat");
            Console.WriteLine("5. Cihaz Ayarla");
            Console.WriteLine("0. Çıkış");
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

                default:
                    Console.WriteLine("Geçersiz seçim, tekrar deneyin.");
                    break;
            }
        }
    }
}