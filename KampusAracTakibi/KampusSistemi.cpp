#include <windows.h>
#include "KampusSistemi.h"
#include <fstream>
#include <sstream>
#include <iomanip>
#include <cctype>
#include <ctime>


KampusSistemi::KampusSistemi() {
    dosyalariYukle();
}

KampusSistemi::~KampusSistemi() {
    for (Kisi* k : kisiler) delete k;
    for (Arac* a : araclar) delete a;
    kisiler.clear();
    araclar.clear();
}

// --- YARDIMCI FONKSÝYONLAR ---

vector<string> KampusSistemi::parcala(const string& satir, char ayrac) const {
    vector<string> sonuc;
    stringstream ss(satir);
    string parca;
    while (getline(ss, parca, ayrac)) {
        sonuc.push_back(parca);
    }
    return sonuc;
}

string KampusSistemi::buyukHarf(string metin) const {
    for (char& c : metin) {
        c = static_cast<char>(toupper(static_cast<unsigned char>(c)));
    }
    return metin;
}

bool KampusSistemi::tcGecerliMi(const string& tc) const {
    if (tc.length() != 11) return false;
    for (char c : tc) {
        if (!isdigit(static_cast<unsigned char>(c))) return false;
    }
    return true;
}
bool KampusSistemi::plakaGecerliMi(const string& p) const {
    if (p.length() < 5 || p.length() > 9) return false;
    if (!isdigit((unsigned char)p[0]) || !isdigit((unsigned char)p[1])) return false;

    int il = stoi(p.substr(0, 2));
    if (il < 1 || il > 81) return false;

    size_t i = 2;
    int harf = 0;
    while (i < p.length() && isalpha((unsigned char)p[i])) { harf++; i++; }
    if (harf < 1 || harf > 3) return false;

    int rakam = 0;
    while (i < p.length() && isdigit((unsigned char)p[i])) { rakam++; i++; }
    return (i == p.length() && rakam >= 2 && rakam <= 4);
}

string KampusSistemi::metinAl(const string& mesaj) const {
    string deger;
    while (true) {
        cout << mesaj;
        getline(cin >> ws, deger);
        if (!deger.empty()) return deger;
        cout << "Bu alan boþ býrakýlamaz!\n";
    }
}

int KampusSistemi::sayiAl(const string& mesaj) const {
    while (true) {
        string giris = metinAl(mesaj);
        try {
            size_t idx;
            int sayi = stoi(giris, &idx);
            if (idx == giris.length()) return sayi;
        }
        catch (...) {}
        cout << "Lütfen geçerli bir tam sayý giriniz!\n";
    }
}

Kisi* KampusSistemi::kisiBul(const string& tc) const {
    for (Kisi* k : kisiler) {
        if (k->getTc() == tc) return k;
    }
    return nullptr;
}

Arac* KampusSistemi::aracBul(const string& plaka) const {
    string aranan = buyukHarf(plaka);
    for (Arac* a : araclar) {
        if (a->getPlaka() == aranan) return a;
    }
    return nullptr;
}

// --- DOSYA OKUMA / YAZMA ---

void KampusSistemi::dosyalariYukle() {
    string satir;

    // 1. personel.txt
    ifstream pDosya("personel.txt");
    if (pDosya.is_open()) {
        while (getline(pDosya, satir)) {
            if (satir.empty()) continue;
            vector<string> p = parcala(satir, '|');
            if (p.size() >= 9) {
                kisiler.push_back(new Personel(p[0], p[1], p[2], p[3], p[4], p[5], p[6], p[7], p[8]));
            }
        }
        pDosya.close();
    }

    // 2. ogrenci.txt
    ifstream oDosya("ogrenci.txt");
    if (oDosya.is_open()) {
        while (getline(oDosya, satir)) {
            if (satir.empty()) continue;
            vector<string> p = parcala(satir, '|');
            if (p.size() >= 10) {
                kisiler.push_back(new Ogrenci(p[0], p[1], p[2], p[3], p[4], p[5], p[6], p[7], p[8], p[9]));
            }
        }
        oDosya.close();
    }

    // 3. araclar.txt
    ifstream aDosya("araclar.txt");
    if (aDosya.is_open()) {
        while (getline(aDosya, satir)) {
            if (satir.empty()) continue;
            vector<string> p = parcala(satir, '|');
            if (p.size() >= 9) {
                try {
                    int yil = stoi(p[6]);
                    int ek1 = stoi(p[7]);
                    if (p[0] == "OTOMOBIL") {
                        araclar.push_back(new Otomobil(p[1], p[2], p[3], p[4], p[5], yil, ek1, p[8]));
                    }
                    else if (p[0] == "MOTOSIKLET") {
                        araclar.push_back(new Motosiklet(p[1], p[2], p[3], p[4], p[5], yil, ek1, p[8]));
                    }
                }
                catch (...) {}
            }
        }
        aDosya.close();
    }
}

void KampusSistemi::personelKaydet() const {
    ofstream dosya("personel.txt");
    for (Kisi* k : kisiler) {
        if (k->tur() == "PERSONEL") {
            dosya << k->dosyaStr() << "\n";
        }
    }
    dosya.close();
}

void KampusSistemi::ogrenciKaydet() const {
    ofstream dosya("ogrenci.txt");
    for (Kisi* k : kisiler) {
        if (k->tur() == "OGRENCI") {
            dosya << k->dosyaStr() << "\n";
        }
    }
    dosya.close();
}

void KampusSistemi::aracKaydet() const {
    ofstream dosya("araclar.txt");
    for (Arac* a : araclar) {
        dosya << a->dosyaStr() << "\n";
    }
    dosya.close();
}

// --- PERSONEL ÝÞLEMLERÝ (P1-P5) ---

void KampusSistemi::personelEkle() {
    cout << "\n--- Yeni Personel Ekle ---\n";
    string tc = metinAl("TC Kimlik No (11 hane): ");
    if (!tcGecerliMi(tc)) {
        cout << "Hata: TC Kimlik No 11 haneli rakamlardan oluþmalýdýr!\n";
        return;
    }
    if (kisiBul(tc) != nullptr) {
        cout << "Hata: Bu TC numarasý sistemde zaten kayýtlý!\n";
        return;
    }

    string ad = metinAl("Ad: ");
    string soyad = metinAl("Soyad: ");
    string tel = metinAl("Telefon: ");
    string email = metinAl("E-posta: ");
    string pNo = metinAl("Personel Sicil No: ");
    string birim = metinAl("Birim: ");
    string gorev = metinAl("Görev: ");
    string tarih = metinAl("Ýþe Baþlama Tarihi (GG.AA.YYYY): ");

    kisiler.push_back(new Personel(tc, ad, soyad, tel, email, pNo, birim, gorev, tarih));
    personelKaydet();
    cout << "Personel baþarýyla eklendi.\n";
}

void KampusSistemi::personelListele() const {
    cout << "\n--- Personel Listesi ---\n";
    cout << left << setw(13) << "TC" << setw(14) << "Ad" << setw(14) << "Soyad"
        << setw(10) << "Sicil No" << setw(20) << "Birim" << setw(18) << "Görev" << endl;
    cout << string(89, '-') << endl;

    bool varMi = false;
    for (Kisi* k : kisiler) {
        if (k->tur() == "PERSONEL") {
            Personel* p = static_cast<Personel*>(k);
            cout << left << setw(13) << p->getTc() << setw(14) << p->getAd()
                << setw(14) << p->getSoyad() << setw(10) << p->getPersonelNo()
                << setw(20) << p->getBirim() << setw(18) << p->getGorev() << endl;
            varMi = true;
        }
    }
    if (!varMi) cout << "Kayýtlý personel bulunamadý.\n";
}

void KampusSistemi::personelAra() const {
    string tc = metinAl("Aranacak Personel TC: ");
    Kisi* k = kisiBul(tc);
    if (k != nullptr && k->tur() == "PERSONEL") {
        k->yazdir();
    }
    else {
        cout << "Bu TC'ye ait personel bulunamadý.\n";
    }
}

void KampusSistemi::personelGuncelle() {
    string tc = metinAl("Güncellenecek Personel TC: ");
    Kisi* k = kisiBul(tc);
    if (k == nullptr || k->tur() != "PERSONEL") {
        cout << "Personel bulunamadý.\n";
        return;
    }
    Personel* p = static_cast<Personel*>(k);
    p->yazdir();

    cout << "\nGüncellenecek Alan:\n1. Telefon\n2. E-posta\n3. Birim\n4. Görev\n0. Ýptal\n";
    int secim = sayiAl("Seçiminiz: ");
    switch (secim) {
    case 1: p->setTelefon(metinAl("Yeni Telefon: ")); break;
    case 2: p->setEmail(metinAl("Yeni E-posta: ")); break;
    case 3: p->setBirim(metinAl("Yeni Birim: ")); break;
    case 4: p->setGorev(metinAl("Yeni Görev: ")); break;
    default: cout << "Ýþlem iptal edildi.\n"; return;
    }
    personelKaydet();
    cout << "Personel bilgileri güncellendi.\n";
}

void KampusSistemi::personelSil() {
    string tc = metinAl("Silinecek Personel TC: ");
    for (auto it = kisiler.begin(); it != kisiler.end(); ++it) {
        if ((*it)->getTc() == tc && (*it)->tur() == "PERSONEL") {
            (*it)->yazdir();
            string onay = metinAl("Silmek istediðinize emin misiniz? (E/H): ");
            if (buyukHarf(onay) == "E") {
                delete* it;
                kisiler.erase(it);
                personelKaydet();
                cout << "Personel silindi.\n";
            }
            else {
                cout << "Silme iþlemi iptal edildi.\n";
            }
            return;
        }
    }
    cout << "Personel bulunamadý.\n";
}

void KampusSistemi::personelMenu() {
    int secim;
    do {
        cout << "\n--- PERSONEL ÝÞLEMLERÝ ---\n";
        cout << "1. Personel Ekle\n2. Personel Listele\n3. Personel Ara\n"
            << "4. Personel Güncelle\n5. Personel Sil\n0. Ana Menüye Dön\n";
        secim = sayiAl("Seçiminiz: ");
        switch (secim) {
        case 1: personelEkle(); break;
        case 2: personelListele(); break;
        case 3: personelAra(); break;
        case 4: personelGuncelle(); break;
        case 5: personelSil(); break;
        case 0: break;
        default: cout << "Geçersiz seçim!\n";
        }
    } while (secim != 0);
}

// --- ÖÐRENCÝ ÝÞLEMLERÝ (O1-O5) ---

void KampusSistemi::ogrenciEkle() {
    cout << "\n--- Yeni Öðrenci Ekle ---\n";
    string tc = metinAl("TC Kimlik No (11 hane): ");
    if (!tcGecerliMi(tc)) {
        cout << "Hata: TC Kimlik No 11 haneli rakamlardan oluþmalýdýr!\n";
        return;
    }
    if (kisiBul(tc) != nullptr) {
        cout << "Hata: Bu TC numarasý sistemde zaten kayýtlý!\n";
        return;
    }

    string ad = metinAl("Ad: ");
    string soyad = metinAl("Soyad: ");
    string tel = metinAl("Telefon: ");
    string email = metinAl("E-posta: ");
    string oNo = metinAl("Öðrenci No: ");
    string bolum = metinAl("Bölüm: ");
    string fak = metinAl("Fakülte: ");
    string tarih = metinAl("Kayýt Tarihi (GG.AA.YYYY): ");
    string sinif;
    while (true) {
        int s = sayiAl("Sýnýf (1/2/3/4): ");
        if (s >= 1 && s <= 4) {
            sinif = to_string(s);
            break;
        }
        cout << "Hata: Sýnýf 1, 2, 3 veya 4 olmalýdýr!\n";
    }

    kisiler.push_back(new Ogrenci(tc, ad, soyad, tel, email, oNo, bolum, fak, tarih, sinif));
    ogrenciKaydet();
    cout << "Öðrenci baþarýyla eklendi.\n";
}

void KampusSistemi::ogrenciListele() const {
    cout << "\n--- Öðrenci Listesi ---\n";
    cout << left << setw(13) << "TC" << setw(14) << "Ad" << setw(14) << "Soyad"
        << setw(12) << "Öðr No" << setw(22) << "Bölüm" << setw(6) << "Sýnýf" << endl;
    cout << string(81, '-') << endl;

    bool varMi = false;
    for (Kisi* k : kisiler) {
        if (k->tur() == "OGRENCI") {
            Ogrenci* o = static_cast<Ogrenci*>(k);
            cout << left << setw(13) << o->getTc() << setw(14) << o->getAd()
                << setw(14) << o->getSoyad() << setw(12) << o->getOgrenciNo()
                << setw(22) << o->getBolum() << setw(6) << o->getSinif() << endl;
            varMi = true;
        }
    }
    if (!varMi) cout << "Kayýtlý öðrenci bulunamadý.\n";
}

void KampusSistemi::ogrenciAra() const {
    string tc = metinAl("Aranacak Öðrenci TC: ");
    Kisi* k = kisiBul(tc);
    if (k != nullptr && k->tur() == "OGRENCI") {
        k->yazdir();
    }
    else {
        cout << "Bu TC'ye ait öðrenci bulunamadý.\n";
    }
}

void KampusSistemi::ogrenciGuncelle() {
    string tc = metinAl("Güncellenecek Öðrenci TC: ");
    Kisi* k = kisiBul(tc);
    if (k == nullptr || k->tur() != "OGRENCI") {
        cout << "Öðrenci bulunamadý.\n";
        return;
    }
    Ogrenci* o = static_cast<Ogrenci*>(k);
    o->yazdir();

    cout << "\nGüncellenecek Alan:\n1. Telefon\n2. E-posta\n3. Bölüm\n4. Sýnýf\n0. Ýptal\n";
    int secim = sayiAl("Seçiminiz: ");
    switch (secim) {
    case 1: o->setTelefon(metinAl("Yeni Telefon: ")); break;
    case 2: o->setEmail(metinAl("Yeni E-posta: ")); break;
    case 3: o->setBolum(metinAl("Yeni Bölüm: ")); break;
    case 4: {
        while (true) {
            int s = sayiAl("Yeni Sýnýf (1/2/3/4): ");
            if (s >= 1 && s <= 4) {
                o->setSinif(to_string(s));
                break;
            }
            cout << "Hata: Sýnýf 1, 2, 3 veya 4 olmalýdýr!\n";
        }
        break;
    }
    default: cout << "Ýþlem iptal edildi.\n"; return;
    }
    ogrenciKaydet();
    cout << "Öðrenci bilgileri güncellendi.\n";
}

void KampusSistemi::ogrenciSil() {
    string tc = metinAl("Silinecek Öðrenci TC: ");
    for (auto it = kisiler.begin(); it != kisiler.end(); ++it) {
        if ((*it)->getTc() == tc && (*it)->tur() == "OGRENCI") {
            (*it)->yazdir();
            string onay = metinAl("Silmek istediðinize emin misiniz? (E/H): ");
            if (buyukHarf(onay) == "E") {
                delete* it;
                kisiler.erase(it);
                ogrenciKaydet();
                cout << "Öðrenci silindi.\n";
            }
            else {
                cout << "Silme iþlemi iptal edildi.\n";
            }
            return;
        }
    }
    cout << "Öðrenci bulunamadý.\n";
}

void KampusSistemi::ogrenciMenu() {
    int secim;
    do {
        cout << "\n--- ÖÐRENCÝ ÝÞLEMLERÝ ---\n";
        cout << "1. Öðrenci Ekle\n2. Öðrenci Listele\n3. Öðrenci Ara\n"
            << "4. Öðrenci Güncelle\n5. Öðrenci Sil\n0. Ana Menüye Dön\n";
        secim = sayiAl("Seçiminiz: ");
        switch (secim) {
        case 1: ogrenciEkle(); break;
        case 2: ogrenciListele(); break;
        case 3: ogrenciAra(); break;
        case 4: ogrenciGuncelle(); break;
        case 5: ogrenciSil(); break;
        case 0: break;
        default: cout << "Geçersiz seçim!\n";
        }
    } while (secim != 0);
}

// --- ARAÇ ÝÞLEMLERÝ (A1-A5) ---

void KampusSistemi::aracEkle() {
    cout << "\n--- Yeni Araç Ekle ---\n";
    cout << "1. Otomobil\n2. Motosiklet\n";
    int tipSecim = sayiAl("Araç Tipi: ");
    if (tipSecim != 1 && tipSecim != 2) {
        cout << "Geçersiz araç tipi!\n";
        return;
    }

    string plaka = buyukHarf(metinAl("Plaka (örn. 34ABC123): "));
    if (!plakaGecerliMi(plaka)) {
        cout << "Hata: Geçersiz plaka formatý! (Boþluksuz giriniz, örn: 34ABC123)\n";
        return;
    }
    if (aracBul(plaka) != nullptr) {
        cout << "Hata: Bu plaka sistemde zaten kayýtlý!\n";
        return;
    }

    string sahipTc = metinAl("Sahibinin TC Kimlik No: ");
    if (kisiBul(sahipTc) == nullptr) {
        cout << "Hata: Bu TC'ye ait kayýtlý bir personel veya öðrenci bulunamadý! Önce kiþiyi ekleyin.\n";
        return;
    }

    string marka = metinAl("Marka: ");
    string model = metinAl("Model: ");
    string renk = metinAl("Renk: ");
    int yil = sayiAl("Model Yýlý: ");

    if (tipSecim == 1) {
        int kapi = sayiAl("Kapý Sayýsý: ");
        string yakit;
        while (true) {
            int y = sayiAl("Yakýt Tipi (1. Benzin, 2. Dizel, 3. Elektrik, 4. Hibrit): ");
            if (y == 1) { yakit = "Benzin"; break; }
            if (y == 2) { yakit = "Dizel"; break; }
            if (y == 3) { yakit = "Elektrik"; break; }
            if (y == 4) { yakit = "Hibrit"; break; }
            cout << "Hata: 1 ile 4 arasýnda bir seçim yapýn!\n";
        }
        araclar.push_back(new Otomobil(plaka, sahipTc, marka, model, renk, yil, kapi, yakit));
    }
    else {
        int cc = sayiAl("Motor Hacmi (cc): ");
        string motoTip;
        while (true) {
            int m = sayiAl("Motosiklet Tipi (1. Naked, 2. Sport, 3. Touring, 4. Scooter): ");
            if (m == 1) { motoTip = "Naked"; break; }
            if (m == 2) { motoTip = "Sport"; break; }
            if (m == 3) { motoTip = "Touring"; break; }
            if (m == 4) { motoTip = "Scooter"; break; }
            cout << "Hata: 1 ile 4 arasýnda bir seçim yapýn!\n";
        }
        araclar.push_back(new Motosiklet(plaka, sahipTc, marka, model, renk, yil, cc, motoTip));
    }

    aracKaydet();
    cout << "Araç baþarýyla eklendi.\n";
}

void KampusSistemi::aracListele() const {
    cout << "\n--- Araç Listesi ---\n";
    cout << left << setw(12) << "Tip" << setw(12) << "Plaka" << setw(13) << "Sahip TC"
        << setw(12) << "Marka" << setw(14) << "Model" << setw(10) << "Renk" << setw(6) << "Yýl" << endl;
    cout << string(79, '-') << endl;

    if (araclar.empty()) {
        cout << "Kayýtlý araç bulunamadý.\n";
        return;
    }
    for (Arac* a : araclar) {
        cout << left << setw(12) << a->tur() << setw(12) << a->getPlaka()
            << setw(13) << a->getSahipTc() << setw(12) << a->getMarka()
            << setw(14) << a->getModel() << setw(10) << a->getRenk()
            << setw(6) << a->getYil() << endl;
    }
}

void KampusSistemi::aracAra() const {
    string plaka = buyukHarf(metinAl("Aranacak Plaka: "));
    Arac* a = aracBul(plaka);
    if (a == nullptr) {
        cout << "Bu plakaya ait araç bulunamadý.\n";
        return;
    }
    a->yazdir();
    Kisi* sahip = kisiBul(a->getSahipTc());
    if (sahip != nullptr) {
        cout << "Sahip Bilgisi -> ";
        sahip->yazdir();
    }
}

void KampusSistemi::aracGuncelle() {
    string plaka = buyukHarf(metinAl("Güncellenecek Araç Plakasý: "));
    Arac* a = aracBul(plaka);
    if (a == nullptr) {
        cout << "Araç bulunamadý.\n";
        return;
    }
    a->yazdir();

    cout << "\nGüncellenecek Alan:\n1. Renk\n2. Model\n0. Ýptal\n";
    int secim = sayiAl("Seçiminiz: ");
    if (secim == 1) a->setRenk(metinAl("Yeni Renk: "));
    else if (secim == 2) a->setModel(metinAl("Yeni Model: "));
    else { cout << "Ýþlem iptal edildi.\n"; return; }

    aracKaydet();
    cout << "Araç bilgileri güncellendi.\n";
}

void KampusSistemi::aracSil() {
    string plaka = buyukHarf(metinAl("Silinecek Araç Plakasý: "));
    for (auto it = araclar.begin(); it != araclar.end(); ++it) {
        if ((*it)->getPlaka() == plaka) {
            (*it)->yazdir();
            string onay = metinAl("Silmek istediðinize emin misiniz? (E/H): ");
            if (buyukHarf(onay) == "E") {
                delete* it;
                araclar.erase(it);
                aracKaydet();
                cout << "Araç silindi.\n";
            }
            else {
                cout << "Silme iþlemi iptal edildi.\n";
            }
            return;
        }
    }
    cout << "Araç bulunamadý.\n";
}

void KampusSistemi::aracMenu() {
    int secim;
    do {
        cout << "\n--- ARAÇ ÝÞLEMLERÝ ---\n";
        cout << "1. Araç Ekle\n2. Araç Listele\n3. Araç Ara\n"
            << "4. Araç Güncelle\n5. Araç Sil\n0. Ana Menüye Dön\n";
        secim = sayiAl("Seçiminiz: ");
        switch (secim) {
        case 1: aracEkle(); break;
        case 2: aracListele(); break;
        case 3: aracAra(); break;
        case 4: aracGuncelle(); break;
        case 5: aracSil(); break;
        case 0: break;
        default: cout << "Geçersiz seçim!\n";
        }
    } while (secim != 0);
}
// --- GÝRÝÞ / ÇIKIÞ ÝÞLEMLERÝ (G1-G4) ---

string KampusSistemi::simdiZaman() const {
    time_t simdi = time(nullptr);
    tm yerel{};
    localtime_s(&yerel, &simdi);
    char tampon[20];
    strftime(tampon, sizeof(tampon), "%d.%m.%Y %H:%M", &yerel);
    return string(tampon);
}

string KampusSistemi::aracSahipTuru(const string& plaka) const {
    Arac* a = aracBul(plaka);
    if (a == nullptr) return "MISAFIR";
    Kisi* k = kisiBul(a->getSahipTc());
    if (k == nullptr) return "MISAFIR";
    return k->tur(); // "PERSONEL" veya "OGRENCI"
}

void KampusSistemi::aracGiris() {
    string plaka = buyukHarf(metinAl("Giriþ Yapan Araç Plakasý: "));
    if (!plakaGecerliMi(plaka)) {
        cout << "Hata: Geçersiz plaka formatý! (Boþluksuz giriniz, örn: 34ABC123)\n";
        return;
    }
    string tarihSaat = simdiZaman();
    string sahipTur = aracSahipTuru(plaka);

    ofstream dosya("giris_cikis.txt", ios::app);
    dosya << plaka << "|GIRIS|" << tarihSaat << "|" << sahipTur << "\n";
    dosya.close();

    cout << "Giriþ kaydedildi: " << plaka << " | " << tarihSaat << " | " << sahipTur << endl;
}

void KampusSistemi::aracCikis() {
    string plaka = buyukHarf(metinAl("Çýkýþ Yapan Araç Plakasý: "));
    if (!plakaGecerliMi(plaka)) {
        cout << "Hata: Geçersiz plaka formatý! (Boþluksuz giriniz, örn: 34ABC123)\n";
        return;
    }
    string tarihSaat = simdiZaman();
    string sahipTur = aracSahipTuru(plaka);

    ofstream dosya("giris_cikis.txt", ios::app);
    dosya << plaka << "|CIKIS|" << tarihSaat << "|" << sahipTur << "\n";
    dosya.close();

    cout << "Çýkýþ kaydedildi: " << plaka << " | " << tarihSaat << " | " << sahipTur << endl;
}

void KampusSistemi::gcListele() const {
    ifstream dosya("giris_cikis.txt");
    if (!dosya.is_open()) {
        cout << "Henüz giriþ-çýkýþ kaydý yok.\n";
        return;
    }

    HANDLE hConsole = GetStdHandle(STD_OUTPUT_HANDLE);
    DWORD mode = 0;
    GetConsoleMode(hConsole, &mode);
    SetConsoleMode(hConsole, mode | ENABLE_VIRTUAL_TERMINAL_PROCESSING);

    cout << "\n--- Giriþ / Çýkýþ Kayýtlarý ---\n";
    cout << left << setw(13) << "Plaka" << setw(10) << "Ýþlem"
        << setw(20) << "Tarih / Saat" << setw(12) << "Sahip Türü" << endl;
    cout << string(55, '-') << endl;

    string satir;
    bool varMi = false;
    while (getline(dosya, satir)) {
        if (satir.empty()) continue;
        vector<string> p = parcala(satir, '|');
        if (p.size() >= 4) {
            if (p[1] == "GIRIS") cout << "\033[92m";      // Parlak Yeþil
            else if (p[1] == "CIKIS") cout << "\033[91m"; // Parlak Kýrmýzý

            cout << left << setw(13) << p[0] << setw(10) << p[1]
                << setw(20) << p[2] << setw(12) << p[3] << "\033[0m" << endl;
            varMi = true;
        }
    }
    if (!varMi) cout << "Kayýt bulunamadý.\n";
    dosya.close();
}

void KampusSistemi::plakaSorgula() const {
    string aranan = buyukHarf(metinAl("Sorgulanacak Plaka: "));
    ifstream dosya("giris_cikis.txt");
    if (!dosya.is_open()) {
        cout << "Henüz giriþ-çýkýþ kaydý yok.\n";
        return;
    }

    cout << "\n--- " << aranan << " Plakasýna Ait Hareketler ---\n";
    string satir;
    bool bulundu = false;
    while (getline(dosya, satir)) {
        if (satir.empty()) continue;
        vector<string> p = parcala(satir, '|');
        if (p.size() >= 4 && p[0] == aranan) {
            cout << p[2] << " | " << p[1] << " | " << p[3] << endl;
            bulundu = true;
        }
    }
    if (!bulundu) cout << "Bu plakaya ait hareket kaydý bulunamadý.\n";
    dosya.close();
}

void KampusSistemi::girisCikisMenu() {
    int secim;
    do {
        cout << "\n--- GÝRÝÞ / ÇIKIÞ ÝÞLEMLERÝ ---\n";
        cout << "1. Araç Giriþi Kaydet\n2. Araç Çýkýþý Kaydet\n"
            << "3. Giriþ / Çýkýþ Listele (Renkli)\n4. Plaka Hareket Sorgula\n0. Ana Menüye Dön\n";
        secim = sayiAl("Seçiminiz: ");
        switch (secim) {
        case 1: aracGiris(); break;
        case 2: aracCikis(); break;
        case 3: gcListele(); break;
        case 4: plakaSorgula(); break;
        case 0: break;
        default: cout << "Geçersiz seçim!\n";
        }
    } while (secim != 0);
}

// --- RAPORLAMA VE ÝSTATÝSTÝKLER (R1-R2) ---

void KampusSistemi::genelIstatistik() const {
    int personelSayisi = 0, ogrenciSayisi = 0;
    for (Kisi* k : kisiler) {
        if (k->tur() == "PERSONEL") personelSayisi++;
        else if (k->tur() == "OGRENCI") ogrenciSayisi++;
    }

    int otoSayisi = 0, motoSayisi = 0;
    for (Arac* a : araclar) {
        if (a->tur() == "OTOMOBIL") otoSayisi++;
        else if (a->tur() == "MOTOSIKLET") motoSayisi++;
    }

    int girisSayisi = 0, cikisSayisi = 0;
    ifstream dosya("giris_cikis.txt");
    string satir;
    while (getline(dosya, satir)) {
        if (satir.empty()) continue;
        vector<string> p = parcala(satir, '|');
        if (p.size() >= 2) {
            if (p[1] == "GIRIS") girisSayisi++;
            else if (p[1] == "CIKIS") cikisSayisi++;
        }
    }

    cout << "\n--- GENEL ÝSTATÝSTÝKLER ---\n";
    cout << "Toplam Personel   : " << personelSayisi << endl;
    cout << "Toplam Öðrenci    : " << ogrenciSayisi << endl;
    cout << "Toplam Otomobil   : " << otoSayisi << endl;
    cout << "Toplam Motosiklet : " << motoSayisi << endl;
    cout << "Toplam Araç       : " << araclar.size() << endl;
    cout << "Toplam Giriþ      : " << girisSayisi << endl;
    cout << "Toplam Çýkýþ      : " << cikisSayisi << endl;
    cout << "Toplam Hareket    : " << (girisSayisi + cikisSayisi) << endl;
}

void KampusSistemi::kisiyeAitAraclar() const {
    string tc = metinAl("Araçlarý Listelenecek Kiþinin TC'si: ");
    Kisi* k = kisiBul(tc);
    if (k == nullptr) {
        cout << "Bu TC'ye ait kayýtlý kiþi bulunamadý.\n";
        return;
    }

    cout << "\nKiþi: " << k->getAd() << " " << k->getSoyad() << " (" << k->tur() << ")\n";
    bool varMi = false;
    for (Arac* a : araclar) {
        if (a->getSahipTc() == tc) {
            a->yazdir();
            varMi = true;
        }
    }
    if (!varMi) cout << "Bu kiþiye ait kayýtlý araç bulunmamaktadýr.\n";
}

void KampusSistemi::raporMenu() {
    int secim;
    do {
        cout << "\n--- RAPORLAMA VE ÝSTATÝSTÝKLER ---\n";
        cout << "1. Genel Ýstatistik\n2. Kiþiye Ait Araçlar\n0. Ana Menüye Dön\n";
        secim = sayiAl("Seçiminiz: ");
        switch (secim) {
        case 1: genelIstatistik(); break;
        case 2: kisiyeAitAraclar(); break;
        case 0: break;
        default: cout << "Geçersiz seçim!\n";
        }
    } while (secim != 0);
}