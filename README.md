# Temat.13-Aplikacja-do-monitoringu-temperatury
## Jak działa aplikacja?

Program symuluje monitoring temperatury w trzech pomieszczeniach: Piwnica (C01), Kuchnia (C02) i Korytarz (C03).

### Co robi krok po kroku?

1. **Tworzy czujniki** – każdy ma swoją nazwę i lokalizację.
2. **Ustawia alarm** – ostrzega gdy temperatura spadnie poniżej 15°C lub wzrośnie powyżej 25°C.
3. **Wykonuje 4 odczyty**:
   - Pomiar 1 – czujnik C01 (Piwnica)
   - Pomiar 2 – czujnik C02 (Kuchnia)
   - Pomiar 3 – czujnik C03 (Korytarz)
   - Pomiar 4 – ponownie czujnik C01 (Piwnica)
4. **Zapisuje każdy odczyt** do listy (historia) z dokładnym czasem pomiaru.
5. **Sprawdza temperaturę** – jeśli jest poza normą, wyświetla ostrzeżenie.
6. **Na koniec pokazuje całą historię** – wszystkie odczyty od najstarszego do najnowszego.
