using System;
using System.Collections.Generic;

namespace KuantumKaos
{
    // D. Özel Hata Yönetimi
    public class KuantumCokusuException : Exception
    {
        public KuantumCokusuException(string id) 
            : base($"SİSTEM ÇÖKTÜ! {id} kimlikli nesne yüzünden Kuantum Çöküşü gerçekleşti!") { }
    }

    // B. Arayüz (Interface)
    public interface IKritik
    {
        void AcilDurumSogutmasi();
    }

    // A. Temel Yapı (Abstract Class)
    public abstract class KuantumNesnesi
    {
        public string ID { get; set; }
        private double _stabilite;
        public int TehlikeSeviyesi { get; set; }

        public double Stabilite
        {
            get { return _stabilite; }
            set
            {
                // Encapsulation ve Hata Fırlatma
                if (value <= 0)
                {
                    _stabilite = 0;
                    throw new KuantumCokusuException(this.ID);
                }
                else if (value > 100)
                {
                    _stabilite = 100;
                }
                else
                {
                    _stabilite = value;
                }
            }
        }

        public KuantumNesnesi(string id, double stabilite)
        {
            ID = id;
            // Setter'ı tetiklemek için property üzerinden atıyoruz
            try 
            {
                 // Constructor'da patlamaması için basit kontrol veya direkt atama
                 // Ancak senaryo gereği set edilirken kontrol edilecek.
                 if(stabilite <= 0) throw new KuantumCokusuException(id);
                 _stabilite = stabilite; 
            }
            catch(KuantumCokusuException) { throw; }
        }

        public abstract void AnalizEt();

        public string DurumBilgisi()
        {
            return $"ID: {ID} | Stabilite: %{Stabilite:F2} | Tehlike: {TehlikeSeviyesi}";
        }
    }

    // C. Nesne Çeşitleri
    public class VeriPaketi : KuantumNesnesi
    {
        public VeriPaketi(string id) : base(id, 100) 
        {
            TehlikeSeviyesi = 1;
        }

        public override void AnalizEt()
        {
            Stabilite -= 5;
            Console.WriteLine("Veri içeriği okundu.");
        }
    }

    public class KaranlikMadde : KuantumNesnesi, IKritik
    {
        public KaranlikMadde(string id) : base(id, 80)
        {
            TehlikeSeviyesi = 5;
        }

        public override void AnalizEt()
        {
            Stabilite -= 15;
            Console.WriteLine("Karanlık Madde analiz edildi.");
        }

        public void AcilDurumSogutmasi()
        {
            Stabilite += 50;
            Console.WriteLine($"{ID} soğutuldu.");
        }
    }

    public class AntiMadde : KuantumNesnesi, IKritik
    {
        public AntiMadde(string id) : base(id, 60)
        {
            TehlikeSeviyesi = 9;
        }

        public override void AnalizEt()
        {
            Console.WriteLine("Evrenin dokusu titriyor...");
            Stabilite -= 25;
        }

        public void AcilDurumSogutmasi()
        {
            Stabilite += 50;
            Console.WriteLine($"{ID} soğutuldu. Kritik seviye düştü.");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<KuantumNesnesi> envanter = new List<KuantumNesnesi>();
            Random rnd = new Random();

            while (true)
            {
                try
                {
                    Console.WriteLine("\n--- KUANTUM AMBARI KONTROL PANELİ ---");
                    Console.WriteLine("1. Yeni Nesne Ekle");
                    Console.WriteLine("2. Tüm Envanteri Listele");
                    Console.WriteLine("3. Nesneyi Analiz Et");
                    Console.WriteLine("4. Acil Durum Soğutması Yap");
                    Console.WriteLine("5. Çıkış");
                    Console.Write("Seçiminiz: ");
                    string secim = Console.ReadLine()!;

                    if (secim == "1")
                    {
                        int tip = rnd.Next(1, 4); // 1, 2 veya 3
                        string yeniId = "NESNE-" + rnd.Next(1000, 9999);
                        
                        if (tip == 1) envanter.Add(new VeriPaketi(yeniId));
                        else if (tip == 2) envanter.Add(new KaranlikMadde(yeniId));
                        else envanter.Add(new AntiMadde(yeniId));
                        
                        Console.WriteLine($"{yeniId} ambara eklendi.");
                    }
                    else if (secim == "2")
                    {
                        foreach (var nesne in envanter)
                        {
                            Console.WriteLine(nesne.DurumBilgisi());
                        }
                    }
                    else if (secim == "3")
                    {
                        Console.Write("Analiz edilecek ID: ");
                        string id = Console.ReadLine()!;
                        var nesne = envanter.Find(n => n.ID == id);
                        if (nesne != null) nesne.AnalizEt();
                        else Console.WriteLine("Nesne bulunamadı.");
                    }
                    else if (secim == "4")
                    {
                        Console.Write("Soğutulacak ID: ");
                        string id = Console.ReadLine()!;
                        var nesne = envanter.Find(n => n.ID == id);
                        
                        if (nesne != null)
                        {
                            // Type Checking
                            if (nesne is IKritik kritikNesne)
                            {
                                kritikNesne.AcilDurumSogutmasi();
                            }
                            else
                            {
                                Console.WriteLine("Bu nesne soğutulamaz!");
                            }
                        }
                        else Console.WriteLine("Nesne bulunamadı.");
                    }
                    else if (secim == "5") break;
                }
                catch (KuantumCokusuException ex)
                {
                    Console.WriteLine("\n*********************************");
                    Console.WriteLine(ex.Message);
                    Console.WriteLine("TAHLİYE BAŞLATILIYOR...");
                    Console.WriteLine("*********************************");
                    break; // Game Over
                }
            }
        }
    }
}