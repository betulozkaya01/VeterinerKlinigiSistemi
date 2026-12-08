#pragma once
#include <vector>
#include <string>
#include "Personel.h"
#include "Ogrenci.h"
#include "Otomobil.h"
#include "Motosiklet.h"

class KampusSistemi {
private:
    vector<Kisi*> kisiler;
    vector<Arac*> araclar;

    vector<string> parcala(const string& satir, char ayrac) const;
    string buyukHarf(string metin) const;
    bool tcGecerliMi(const string& tc) const;
    bool plakaGecerliMi(const string& plaka) const;
    int sayiAl(const string& mesaj) const;
    string metinAl(const string& mesaj) const;
    string simdiZaman() const;
    string aracSahipTuru(const string& plaka) const;

    Kisi* kisiBul(const string& tc) const;
    Arac* aracBul(const string& plaka) const;

    void dosyalariYukle();
    void personelKaydet() const;
    void ogrenciKaydet() const;
    void aracKaydet() const;

    // Personel (P1-P5)
    void personelEkle();
    void personelListele() const;
    void personelAra() const;
    void personelGuncelle();
    void personelSil();

    // Öğrenci (O1-O5)
    void ogrenciEkle();
    void ogrenciListele() const;
    void ogrenciAra() const;
    void ogrenciGuncelle();
    void ogrenciSil();

    // Araç (A1-A5)
    void aracEkle();
    void aracListele() const;
    void aracAra() const;
    void aracGuncelle();
    void aracSil();

    // Giriş / Çıkış (G1-G4)
    void aracGiris();
    void aracCikis();
    void gcListele() const;
    void plakaSorgula() const;

    // Raporlama (R1-R2)
    void genelIstatistik() const;
    void kisiyeAitAraclar() const;

public:
    KampusSistemi();
    ~KampusSistemi();

    void personelMenu();
    void ogrenciMenu();
    void aracMenu();
    void girisCikisMenu();
    void raporMenu();
};