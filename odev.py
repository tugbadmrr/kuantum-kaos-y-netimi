from abc import ABC, abstractmethod
import random

# D. Özel Hata
class KuantumCokusuException(Exception):
    def __init__(self, id_val):
        self.message = f"SİSTEM ÇÖKTÜ! {id_val} kimlikli nesne yüzünden Kuantum Çöküşü gerçekleşti!"
        super().__init__(self.message)

# B. Arayüz (Python'da Abstract Class olarak simüle edilir)
class IKritik(ABC):
    @abstractmethod
    def acil_durum_sogutmasi(self):
        pass

# A. Temel Yapı
class KuantumNesnesi(ABC):
    def __init__(self, id_val, stabilite):
        self.id = id_val
        self.tehlike_seviyesi = 0
        self._stabilite = 0 # Property tetiklensin diye geçici değer
        self.stabilite = stabilite # Setter'ı çağırır

    @property
    def stabilite(self):
        return self._stabilite

    @stabilite.setter
    def stabilite(self, value):
        if value <= 0:
            self._stabilite = 0
            raise KuantumCokusuException(self.id)
        elif value > 100:
            self._stabilite = 100
        else:
            self._stabilite = value

    @abstractmethod
    def analiz_et(self):
        pass

    def durum_bilgisi(self):
        return f"ID: {self.id} | Stabilite: %{self.stabilite:.2f} | Tehlike: {self.tehlike_seviyesi}"

# C. Nesne Çeşitleri
class VeriPaketi(KuantumNesnesi):
    def __init__(self, id_val):
        super().__init__(id_val, 100)
        self.tehlike_seviyesi = 1

    def analiz_et(self):
        self.stabilite -= 5
        print("Veri içeriği okundu.")

class KaranlikMadde(KuantumNesnesi, IKritik):
    def __init__(self, id_val):
        super().__init__(id_val, 80)
        self.tehlike_seviyesi = 5

    def analiz_et(self):
        self.stabilite -= 15
        print("Karanlık Madde analiz edildi.")

    def acil_durum_sogutmasi(self):
        self.stabilite += 50
        print(f"{self.id} soğutuldu.")

class AntiMadde(KuantumNesnesi, IKritik):
    def __init__(self, id_val):
        super().__init__(id_val, 60)
        self.tehlike_seviyesi = 9

    def analiz_et(self):
        print("Evrenin dokusu titriyor...")
        self.stabilite -= 25

    def acil_durum_sogutmasi(self):
        self.stabilite += 50
        print(f"{self.id} soğutuldu. Kritik seviye düştü.")

# Main Loop
def main():
    envanter = []
    
    while True:
        try:
            print("\n--- KUANTUM AMBARI KONTROL PANELİ ---")
            print("1. Yeni Nesne Ekle")
            print("2. Tüm Envanteri Listele")
            print("3. Nesneyi Analiz Et")
            print("4. Acil Durum Soğutması Yap")
            print("5. Çıkış")
            secim = input("Seçiminiz: ")

            if secim == "1":
                tip = random.randint(1, 3)
                yeni_id = f"NESNE-{random.randint(1000, 9999)}"
                if tip == 1: envanter.append(VeriPaketi(yeni_id))
                elif tip == 2: envanter.append(KaranlikMadde(yeni_id))
                else: envanter.append(AntiMadde(yeni_id))
                print(f"{yeni_id} eklendi.")

            elif secim == "2":
                for nesne in envanter:
                    print(nesne.durum_bilgisi())

            elif secim == "3":
                id_val = input("ID giriniz: ")
                nesne = next((n for n in envanter if n.id == id_val), None)
                if nesne: nesne.analiz_et()
                else: print("Nesne bulunamadı.")

            elif secim == "4":
                id_val = input("ID giriniz: ")
                nesne = next((n for n in envanter if n.id == id_val), None)
                if nesne:
                    # Type Checking
                    if isinstance(nesne, IKritik):
                        nesne.acil_durum_sogutmasi()
                    else:
                        print("Bu nesne soğutulamaz!")
                else: print("Nesne bulunamadı.")

            elif secim == "5":
                break

        except KuantumCokusuException as e:
            print("\n*********************************")
            print(e)
            print("TAHLİYE BAŞLATILIYOR...")
            print("*********************************")
            break

if __name__ == "__main__":
    main()