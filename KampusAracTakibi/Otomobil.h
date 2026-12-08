#pragma once
#include "Arac.h"

class Otomobil : public Arac {
private:
    int kapiSayisi;
    string yakitTipi; // Benzin / Dizel / Elektrik / Hibrit

public:
    Otomobil() : kapiSayisi(4) { tip = "OTOMOBIL"; }
    Otomobil(string plaka, string sahipTc, string marka, string model, string renk, int yil,
        int kapiSayisi, string yakitTipi);

    int getKapiSayisi() const { return kapiSayisi; }
    string getYakitTipi() const { return yakitTipi; }

    void setKapiSayisi(int k) { kapiSayisi = k; }
    void setYakitTipi(const string& y) { yakitTipi = y; }

    void yazdir() const override;
    string dosyaStr() const override;
    string tur() const override { return "OTOMOBIL"; }
};
