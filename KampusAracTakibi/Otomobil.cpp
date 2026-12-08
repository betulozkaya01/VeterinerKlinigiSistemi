#include "Otomobil.h"

Otomobil::Otomobil(string plaka, string sahipTc, string marka, string model, string renk, int yil,
    int kapiSayisi, string yakitTipi)
    : Arac(plaka, sahipTc, marka, model, renk, yil, "OTOMOBIL"),
    kapiSayisi(kapiSayisi), yakitTipi(yakitTipi) {}

void Otomobil::yazdir() const {
    cout << "[OTOMOBÝL] Plaka: " << plaka
        << " | Sahip TC: " << sahipTc
        << " | " << marka << " " << model
        << " | Renk: " << renk
        << " | Yýl: " << yil
        << " | Kapý: " << kapiSayisi
        << " | Yakýt: " << yakitTipi << endl;
}

string Otomobil::dosyaStr() const {
    // Format: TIP|Plaka|TC|Marka|Model|Renk|Yil|EkAlan1|EkAlan2
    return "OTOMOBIL|" + plaka + "|" + sahipTc + "|" + marka + "|" + model + "|" +
        renk + "|" + to_string(yil) + "|" + to_string(kapiSayisi) + "|" + yakitTipi;
}