#pragma once
#include "Arac.h"

class Motosiklet : public Arac {
private:
    int motorHacmi;   // cc
    string motoTipi;  // Naked / Sport / Touring / Scooter

public:
    Motosiklet() : motorHacmi(0) { tip = "MOTOSIKLET"; }
    Motosiklet(string plaka, string sahipTc, string marka, string model, string renk, int yil,
        int motorHacmi, string motoTipi);

    int getMotorHacmi() const { return motorHacmi; }
    string getMotoTipi() const { return motoTipi; }

    void setMotorHacmi(int cc) { motorHacmi = cc; }
    void setMotoTipi(const string& t) { motoTipi = t; }

    void yazdir() const override;
    string dosyaStr() const override;
    string tur() const override { return "MOTOSIKLET"; }
};