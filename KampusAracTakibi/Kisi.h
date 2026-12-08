#pragma once
#include <iostream>
#include <string>

using namespace std;

class Kisi {
protected:
    string tc;
    string ad;
    string soyad;
    string telefon;
    string email;

public:
    Kisi() {}
    Kisi(string tc, string ad, string soyad, string telefon, string email)
        : tc(tc), ad(ad), soyad(soyad), telefon(telefon), email(email) {}

    virtual ~Kisi() {} // Polimorfik silme için sanal yıkıcı (destructor)

    // Getter ve Setterlar (Kapsülleme)
    string getTc() const { return tc; }
    string getAd() const { return ad; }
    string getSoyad() const { return soyad; }
    string getTelefon() const { return telefon; }
    string getEmail() const { return email; }

    void setTc(const string& tc) { this->tc = tc; }
    void setAd(const string& ad) { this->ad = ad; }
    void setSoyad(const string& soyad) { this->soyad = soyad; }
    void setTelefon(const string& telefon) { this->telefon = telefon; }
    void setEmail(const string& email) { this->email = email; }

    // Zorunlu saf sanal (pure virtual) fonksiyonlar
    virtual void yazdir() const = 0;
    virtual string dosyaStr() const = 0;
    virtual string tur() const = 0; // "PERSONEL" veya "OGRENCI"
};
