import java.util.ArrayList;
import java.util.List;
import java.util.Random;
import java.util.Scanner;

public class KuantumKaosYoneti {

    // D. Özel Hata
    static class KuantumCokusuException extends RuntimeException {
        public KuantumCokusuException(String id) {
            super("SİSTEM ÇÖKTÜ! " + id + " kimlikli nesne yüzünden Kuantum Çöküşü gerçekleşti!");
        }
    }

    // B. Arayüz
    interface IKritik {
        void acilDurumSogutmasi();
    }

    // A. Abstract Class
    static abstract class KuantumNesnesi {
        protected String id;
        protected double stabilite;
        protected int tehlikeSeviyesi;

        public KuantumNesnesi(String id, double stabilite) {
            this.id = id;
            setStabilite(stabilite);
        }

        public String getId() {
            return id;
        }

        public void setStabilite(double value) {
            if (value <= 0) {
                this.stabilite = 0;
                throw new KuantumCokusuException(this.id);
            } else if (value > 100) {
                this.stabilite = 100;
            } else {
                this.stabilite = value;
            }
        }

        public double getStabilite() {
            return stabilite;
        }

        public abstract void analizEt();

        public String durumBilgisi() {
            return String.format("ID: %s | Stabilite: %%%.2f | Tehlike: %d", id, stabilite, tehlikeSeviyesi);
        }
    }

    // C. Nesne Çeşitleri
    static class VeriPaketi extends KuantumNesnesi {
        public VeriPaketi(String id) {
            super(id, 100);
            this.tehlikeSeviyesi = 1;
        }

        @Override
        public void analizEt() {
            setStabilite(getStabilite() - 5);
            System.out.println("Veri içeriği okundu.");
        }
    }

    static class KaranlikMadde extends KuantumNesnesi implements IKritik {
        public KaranlikMadde(String id) {
            super(id, 80);
            this.tehlikeSeviyesi = 5;
        }

        @Override
        public void analizEt() {
            setStabilite(getStabilite() - 15);
            System.out.println("Karanlık Madde analiz edildi.");
        }

        @Override
        public void acilDurumSogutmasi() {
            setStabilite(getStabilite() + 50);
            System.out.println(id + " soğutuldu.");
        }
    }

    static class AntiMadde extends KuantumNesnesi implements IKritik {
        public AntiMadde(String id) {
            super(id, 60);
            this.tehlikeSeviyesi = 9;
        }

        @Override
        public void analizEt() {
            System.out.println("Evrenin dokusu titriyor...");
            setStabilite(getStabilite() - 25);
        }

        @Override
        public void acilDurumSogutmasi() {
            setStabilite(getStabilite() + 50);
            System.out.println(id + " soğutuldu. Kritik seviye düştü.");
        }
    }

    // Main Loop
    public static void main(String[] args) {
        List<KuantumNesnesi> envanter = new ArrayList<>();
        Scanner scanner = new Scanner(System.in);
        Random rnd = new Random();

        while (true) {
            try {
                System.out.println("\n--- KUANTUM AMBARI KONTROL PANELİ ---");
                System.out.println("1. Yeni Nesne Ekle");
                System.out.println("2. Tüm Envanteri Listele");
                System.out.println("3. Nesneyi Analiz Et");
                System.out.println("4. Acil Durum Soğutması Yap");
                System.out.println("5. Çıkış");
                System.out.print("Seçiminiz: ");

                String secim = scanner.next();

                if (secim.equals("1")) {
                    int tip = rnd.nextInt(3);
                    String yeniId = "NESNE-" + rnd.nextInt(9000) + 1000;
                    if (tip == 0)
                        envanter.add(new VeriPaketi(yeniId));
                    else if (tip == 1)
                        envanter.add(new KaranlikMadde(yeniId));
                    else
                        envanter.add(new AntiMadde(yeniId));
                    System.out.println(yeniId + " eklendi.");
                } else if (secim.equals("2")) {
                    for (KuantumNesnesi kn : envanter) {
                        System.out.println(kn.durumBilgisi());
                    }
                } else if (secim.equals("3")) {
                    System.out.print("ID giriniz: ");
                    String id = scanner.next();
                    boolean bulundu = false;
                    for (KuantumNesnesi kn : envanter) {
                        if (kn.getId().equals(id)) {
                            kn.analizEt();
                            bulundu = true;
                            break;
                        }
                    }
                    if (!bulundu)
                        System.out.println("Nesne bulunamadı.");
                } else if (secim.equals("4")) {
                    System.out.print("ID giriniz: ");
                    String id = scanner.next();
                    boolean bulundu = false;
                    for (KuantumNesnesi kn : envanter) {
                        if (kn.getId().equals(id)) {
                            // Type Checking
                            if (kn instanceof IKritik) {
                                ((IKritik) kn).acilDurumSogutmasi();
                            } else {
                                System.out.println("Bu nesne soğutulamaz!");
                            }
                            bulundu = true;
                            break;
                        }
                    }
                    if (!bulundu)
                        System.out.println("Nesne bulunamadı.");
                } else if (secim.equals("5")) {
                    break;
                }
            } catch (KuantumCokusuException e) {
                System.out.println("\n*********************************");
                System.out.println(e.getMessage());
                System.out.println("TAHLİYE BAŞLATILIYOR...");
                System.out.println("*********************************");
                break;
            }
        }
        scanner.close();
    }
}