#pragma once
#include "Kisi.h"

class Personel : public Kisi {
private:
    string personelNo;
    string birim;
    string gorev;
    string iseBaslamaTarihi;

public:
    Personel() {}
    Personel(string tc, string ad, string soyad, string telefon, string email,
        string personelNo, string birim, string gorev, string iseBaslamaTarihi);

    // Getter ve Setterlar
    string getPersonelNo() const { return personelNo; }
    string getBirim() const { return birim; }
    string getGorev() const { return gorev; }
    string getIseBaslamaTarihi() const { return iseBaslamaTarihi; }

    void setPersonelNo(const string& no) { personelNo = no; }
    void setBirim(const string& b) { birim = b; }
    void setGorev(const string& g) { gorev = g; }
    void setIseBaslamaTarihi(const string& t) { iseBaslamaTarihi = t; }

    // Sanal fonksiyonların ezilmesi (override)
    void yazdir() const override;
    string dosyaStr() const override;
    string tur() const override { return "PERSONEL"; }
};