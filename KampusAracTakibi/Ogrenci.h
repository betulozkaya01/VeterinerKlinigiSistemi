#pragma once
#include "Kisi.h"

class Ogrenci : public Kisi {
private:
    string ogrenciNo;
    string bolum;
    string fakulte;
    string kayitTarihi;
    string sinif;

public:
    Ogrenci() {}
    Ogrenci(string tc, string ad, string soyad, string telefon, string email,
        string ogrenciNo, string bolum, string fakulte, string kayitTarihi, string sinif);

    // Getter ve Setterlar
    string getOgrenciNo() const { return ogrenciNo; }
    string getBolum() const { return bolum; }
    string getFakulte() const { return fakulte; }
    string getKayitTarihi() const { return kayitTarihi; }
    string getSinif() const { return sinif; }

    void setOgrenciNo(const string& no) { ogrenciNo = no; }
    void setBolum(const string& b) { bolum = b; }
    void setFakulte(const string& f) { fakulte = f; }
    void setKayitTarihi(const string& t) { kayitTarihi = t; }
    void setSinif(const string& s) { sinif = s; }

    void yazdir() const override;
    string dosyaStr() const override;
    string tur() const override { return "OGRENCI"; }
};
