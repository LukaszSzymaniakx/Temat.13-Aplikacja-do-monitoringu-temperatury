import datetime
import random


class Sensor:
    def __init__(self, nazwa, miejsce):
        self.nazwa = nazwa
        self.miejsce = miejsce

    def mierz(self):
        temp = random.uniform(-10, 40)
        return round(temp, 1)


class Reading:
    def __init__(self, sensor, temperatura):
        self.sensor = sensor
        self.temperatura = temperatura
        self.czas = datetime.datetime.now()

    def info(self):
        print(f"[{self.czas.strftime('%H:%M:%S')}] {self.sensor.nazwa} ({self.sensor.miejsce}): {self.temperatura}°C")


class Alert:
    def __init__(self, dolny, gorny):
        self.dolny = dolny
        self.gorny = gorny

    def ostrzezenie(self, odczyt):
        if odczyt.temperatura < self.dolny:
            print(f"!!! ALERT OSTRZEZENIE !!! Za zimno! {odczyt.temperatura}°C (ponizej {self.dolny}°C)")
            return True
        elif odczyt.temperatura > self.gorny:
            print(f"!!! ALERT OSTRZEZENIE !!! Za goraco! {odczyt.temperatura}°C (powyzej {self.gorny}°C)")
            return True
        else:
            print(f"Temperatura {odczyt.temperatura}°C - OK")
            return False


print("=== APLIKACJA MONITORINGU TEMPERATURY ===\n")

sensor1 = Sensor("C01", "Piwnica")
sensor2 = Sensor("C02", "Kuchnia")
sensor3 = Sensor("C03", "Korytarz")

alarm = Alert(15, 25)
historia = []

print("--- Wykonywanie odczytów z pomieszczeń ---\n")

print("[Pomiar nr 1 - pierwszy odczyt z czujnika C01]")
temp1 = sensor1.mierz()
r1 = Reading(sensor1, temp1)
historia.append(r1)
r1.info()
alarm.ostrzezenie(r1)
print()

print("[Pomiar nr 2 - odczyt z czujnika C02]")
temp2 = sensor2.mierz()
r2 = Reading(sensor2, temp2)
historia.append(r2)
r2.info()
alarm.ostrzezenie(r2)
print()

print("[Pomiar nr 3 - odczyt z czujnika C03]")
temp3 = sensor3.mierz()
r3 = Reading(sensor3, temp3)
historia.append(r3)
r3.info()
alarm.ostrzezenie(r3)
print()

print("[Pomiar nr 4 - DRUGI POMIAR z tego samego czujnika C01 (Piwnica)]")
temp4 = sensor1.mierz()
r4 = Reading(sensor1, temp4)
historia.append(r4)
r4.info()
alarm.ostrzezenie(r4)
print("(Uwaga: to drugi pomiar z tego samego czujnika)\n")

print("\n=== HISTORIA WSZYSTKICH ODCZYTÓW ===")
for i in range(len(historia)):

    if i == 0:
        komentarz = " (pierwszy pomiar z C01)"
    elif i == 1:
        komentarz = " (pomiar z C02)"
    elif i == 2:
        komentarz = " (pomiar z C03)"
    elif i == 3:
        komentarz = " (DRUGI pomiar z C01 - powtórzony)"
    else:
        komentarz = ""

    print(
        f"{i + 1}. {historia[i].czas.strftime('%H:%M:%S')} - {historia[i].sensor.nazwa}: {historia[i].temperatura}°C{komentarz}")

print(f"\nŁączna liczba odczytów: {len(historia)}")
print("\n=== KONIEC ===")
