#include "Motosiklet.h"

Motosiklet::Motosiklet(string plaka, string sahipTc, string marka, string model, string renk, int yil,
    int motorHacmi, string motoTipi)
    : Arac(plaka, sahipTc, marka, model, renk, yil, "MOTOSIKLET"),
    motorHacmi(motorHacmi), motoTipi(motoTipi) {}

void Motosiklet::yazdir() const {
    cout << "[MOTOSÝKLET] Plaka: " << plaka
        << " | Sahip TC: " << sahipTc
        << " | " << marka << " " << model
        << " | Renk: " << renk
        << " | Yýl: " << yil
        << " | Motor: " << motorHacmi << " cc"
        << " | Tip: " << motoTipi << endl;
}

string Motosiklet::dosyaStr() const {
    // Format: TIP|Plaka|TC|Marka|Model|Renk|Yil|EkAlan1|EkAlan2
    return "MOTOSIKLET|" + plaka + "|" + sahipTc + "|" + marka + "|" + model + "|" +
        renk + "|" + to_string(yil) + "|" + to_string(motorHacmi) + "|" + motoTipi;
}