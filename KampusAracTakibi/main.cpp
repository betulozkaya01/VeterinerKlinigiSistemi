#include <iostream>
#include <windows.h>
#include "KampusSistemi.h"

using namespace std;

void anaMenuGoster() {
    cout << "\n========================================\n";
    cout << "   KAMPÜS ARAÇ KAYIT VE TAKÝP SÝSTEMÝ\n";
    cout << "========================================\n";
    cout << "1. Personel Ýþlemleri\n";
    cout << "2. Öðrenci Ýþlemleri\n";
    cout << "3. Araç Ýþlemleri\n";
    cout << "4. Giriþ / Çýkýþ Ýþlemleri\n";
    cout << "5. Raporlama ve Ýstatistikler\n";
    cout << "0. Çýkýþ\n";
    cout << "Seçiminiz: ";
}

int main() {
    SetConsoleCP(1254);
    SetConsoleOutputCP(1254);

    KampusSistemi sistem;
    int secim;

    do {
        anaMenuGoster();
        if (!(cin >> secim)) {
            cin.clear();
            cin.ignore(1000, '\n');
            secim = -1;
        }

        switch (secim) {
        case 1: sistem.personelMenu(); break;
        case 2: sistem.ogrenciMenu(); break;
        case 3: sistem.aracMenu(); break;
        case 4: sistem.girisCikisMenu(); break;
        case 5: sistem.raporMenu(); break;
        case 0: cout << "Programdan çýkýlýyor...\n"; break;
        default: cout << "Geçersiz seçim! Tekrar deneyin.\n";
        }
    } while (secim != 0);

    return 0;
}