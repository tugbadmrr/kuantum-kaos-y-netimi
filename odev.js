const readline = require('readline');

const rl = readline.createInterface({
    input: process.stdin,
    output: process.stdout
});

const sor = (soru) => {
    return new Promise((resolve) => {
        rl.question(soru, resolve);
    });
};

// D. Özel Hata
class KuantumCokusuException extends Error {
    constructor(id) {
        super(`SİSTEM ÇÖKTÜ! ${id} kimlikli nesne yüzünden Kuantum Çöküşü gerçekleşti!`);
        this.name = "KuantumCokusuException";
    }
}

// B. Arayüz (Simülasyon için Base Class)
// JS'de interface olmadığından, bu class sadece "instanceof" kontrolü için kullanılacak.
class IKritik {}

// A. Temel Yapı
class KuantumNesnesi {
    constructor(id, stabilite) {
        this.id = id;
        this._stabilite = 0;
        this.tehlikeSeviyesi = 0;
        this.stabilite = stabilite; // Setter tetiklenir
    }

    get stabilite() {
        return this._stabilite;
    }

    set stabilite(value) {
        if (value <= 0) {
            this._stabilite = 0;
            throw new KuantumCokusuException(this.id);
        } else if (value > 100) {
            this._stabilite = 100;
        } else {
            this._stabilite = value;
        }
    }

    analizEt() {
        throw new Error("Abstract metod 'analizEt' implemente edilmelidir.");
    }

    durumBilgisi() {
        return `ID: ${this.id} | Stabilite: %${this.stabilite.toFixed(2)} | Tehlike: ${this.tehlikeSeviyesi}`;
    }
}

// C. Nesne Çeşitleri
class VeriPaketi extends KuantumNesnesi {
    constructor(id) {
        super(id, 100);
        this.tehlikeSeviyesi = 1;
    }

    analizEt() {
        this.stabilite -= 5;
        console.log("Veri içeriği okundu.");
    }
}

// JS'de çoklu kalıtım yoktur, bu yüzden Mixin yapısı veya zincirleme kullanılır.
// Ancak "isinstanceof IKritik" kontrolü istendiği için prototip zincirine manuel ekleme
// ya da mantıksal kontrol yapabiliriz. Burada hiyerarşiyi bozmadan
// IKritik'i bir "Mixin" gibi davranan ama extend edilen bir yapı kuracağız.
// Basitlik adına: Kritik nesneler IKritik'i de extend eder diyemeyiz (zaten KuantumNesnesi).
// ÇÖZÜM: JS'de type-check için genelde bir property kontrol edilir ama biz 
// C# benzeri yapı için manuel bir flag kullanacağız ya da bu sınıfların IKritik olduğunu varsayacağız.

class KaranlikMadde extends KuantumNesnesi {
    constructor(id) {
        super(id, 80);
        this.tehlikeSeviyesi = 5;
    }
    
    // JS Trick: instanceof kontrolü için
    get isKritik() { return true; }

    analizEt() {
        this.stabilite -= 15;
        console.log("Karanlık Madde analiz edildi.");
    }

    acilDurumSogutmasi() {
        this.stabilite += 50;
        console.log(`${this.id} soğutuldu.`);
    }
}

class AntiMadde extends KuantumNesnesi {
    constructor(id) {
        super(id, 60);
        this.tehlikeSeviyesi = 9;
    }

    get isKritik() { return true; }

    analizEt() {
        console.log("Evrenin dokusu titriyor...");
        this.stabilite -= 25;
    }

    acilDurumSogutmasi() {
        this.stabilite += 50;
        console.log(`${this.id} soğutuldu. Kritik seviye düştü.`);
    }
}

async function main() {
    const envanter = [];
    
    while (true) {
        try {
            console.log("\n--- KUANTUM AMBARI KONTROL PANELİ ---");
            console.log("1. Yeni Nesne Ekle");
            console.log("2. Tüm Envanteri Listele");
            console.log("3. Nesneyi Analiz Et");
            console.log("4. Acil Durum Soğutması Yap");
            console.log("5. Çıkış");
            
            const secim = await sor("Seçiminiz: ");

            if (secim === "1") {
                const tip = Math.floor(Math.random() * 3);
                const yeniId = "NESNE-" + Math.floor(Math.random() * 9000 + 1000);
                
                if (tip === 0) envanter.push(new VeriPaketi(yeniId));
                else if (tip === 1) envanter.push(new KaranlikMadde(yeniId));
                else envanter.push(new AntiMadde(yeniId));
                
                console.log(`${yeniId} eklendi.`);
            }
            else if (secim === "2") {
                envanter.forEach(n => console.log(n.durumBilgisi()));
            }
            else if (secim === "3") {
                const id = await sor("ID giriniz: ");
                const nesne = envanter.find(n => n.id === id);
                if (nesne) nesne.analizEt();
                else console.log("Nesne bulunamadı.");
            }
            else if (secim === "4") {
                const id = await sor("ID giriniz: ");
                const nesne = envanter.find(n => n.id === id);
                if (nesne) {
                    // Type Checking (Duck Typing)
                    if (nesne.isKritik && typeof nesne.acilDurumSogutmasi === 'function') {
                        nesne.acilDurumSogutmasi();
                    } else {
                        console.log("Bu nesne soğutulamaz!");
                    }
                } else {
                    console.log("Nesne bulunamadı.");
                }
            }
            else if (secim === "5") {
                rl.close();
                break;
            }

        } catch (e) {
            if (e.name === "KuantumCokusuException") {
                console.log("\n*********************************");
                console.log(e.message);
                console.log("TAHLİYE BAŞLATILIYOR...");
                console.log("*********************************");
                rl.close();
                break;
            } else {
                console.log("Bilinmeyen bir hata:", e);
            }
        }
    }
}

main();