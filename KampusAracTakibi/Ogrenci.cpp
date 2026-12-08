#include "Ogrenci.h"

Ogrenci::Ogrenci(string tc, string ad, string soyad, string telefon, string email,
    string ogrenciNo, string bolum, string fakulte, string kayitTarihi, string sinif)
    : Kisi(tc, ad, soyad, telefon, email),
    ogrenciNo(ogrenciNo), bolum(bolum), fakulte(fakulte), kayitTarihi(kayitTarihi), sinif(sinif) {}

void Ogrenci::yazdir() const {
    cout << "[ÖÐRENCÝ] " << ad << " " << soyad
        << " | TC: " << tc
        << " | Öðr No: " << ogrenciNo
        << " | Fakülte: " << fakulte
        << " | Bölüm: " << bolum
        << " | Sýnýf: " << sinif
        << " | Tel: " << telefon
        << " | E-posta: " << email
        << " | Kayýt: " << kayitTarihi << endl;
}

string Ogrenci::dosyaStr() const {
    // Format: TC|Ad|Soyad|Tel|Email|OgrNo|Bolum|Fak|Tarih|Sinif
    return tc + "|" + ad + "|" + soyad + "|" + telefon + "|" + email + "|" +
        ogrenciNo + "|" + bolum + "|" + fakulte + "|" + kayitTarihi + "|" + sinif;
}