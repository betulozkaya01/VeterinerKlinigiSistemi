#include "Personel.h"

Personel::Personel(string tc, string ad, string soyad, string telefon, string email,
    string personelNo, string birim, string gorev, string iseBaslamaTarihi)
    : Kisi(tc, ad, soyad, telefon, email),
    personelNo(personelNo), birim(birim), gorev(gorev), iseBaslamaTarihi(iseBaslamaTarihi) {}

void Personel::yazdir() const {
    cout << "[PERSONEL] " << ad << " " << soyad
        << " | TC: " << tc
        << " | Sicil No: " << personelNo
        << " | Birim: " << birim
        << " | Görev: " << gorev
        << " | Tel: " << telefon
        << " | E-posta: " << email
        << " | Baþlama: " << iseBaslamaTarihi << endl;
}

string Personel::dosyaStr() const {
    // Format: TC|Ad|Soyad|Tel|Email|PersNo|Birim|Gorev|Tarih
    return tc + "|" + ad + "|" + soyad + "|" + telefon + "|" + email + "|" +
        personelNo + "|" + birim + "|" + gorev + "|" + iseBaslamaTarihi;
}