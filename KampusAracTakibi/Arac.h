#pragma once
#include <iostream>
#include <string>

using namespace std;

class Arac {
protected:
    string plaka;
    string sahipTc;
    string marka;
    string model;
    string renk;
    int yil;
    string tip; // "OTOMOBIL" veya "MOTOSIKLET"

public:
    Arac() : yil(0) {}
    Arac(string plaka, string sahipTc, string marka, string model, string renk, int yil, string tip)
        : plaka(plaka), sahipTc(sahipTc), marka(marka), model(model), renk(renk), yil(yil), tip(tip) {}

    virtual ~Arac() {}

    // Getter ve Setterlar
    string getPlaka() const { return plaka; }
    string getSahipTc() const { return sahipTc; }
    string getMarka() const { return marka; }
    string getModel() const { return model; }
    string getRenk() const { return renk; }
    int getYil() const { return yil; }
    string getTip() const { return tip; }

    void setPlaka(const string& p) { plaka = p; }
    void setSahipTc(const string& tc) { sahipTc = tc; }
    void setMarka(const string& m) { marka = m; }
    void setModel(const string& m) { model = m; }
    void setRenk(const string& r) { renk = r; }
    void setYil(int y) { yil = y; }
    void setTip(const string& t) { tip = t; }

    // Saf sanal fonksiyonlar
    virtual void yazdir() const = 0;
    virtual string dosyaStr() const = 0;
    virtual string tur() const = 0;
};
