using System;
using System.Collections.Generic;

class Sensor
{
    public string nazwa;
    public string miejsce;
    Random rand = new Random();

    public Sensor(string nazwa, string miejsce)
    {
        this.nazwa = nazwa;
        this.miejsce = miejsce;
    }

    public double Mierz()
    {
        double temp = rand.NextDouble() * 50 - 10; 
        return Math.Round(temp, 1);
    }
}

class Reading
{
    public Sensor sensor;
    public double temperatura;
    public DateTime czas;

    public Reading(Sensor sensor, double temperatura)
    {
        this.sensor = sensor;
        this.temperatura = temperatura;
        this.czas = DateTime.Now;
    }

    public void Info()
    {
        Console.WriteLine($"[{czas:HH:mm:ss}] {sensor.nazwa} ({sensor.miejsce}): {temperatura}°C");
    }
}

class Alert
{
    public double dolny_prog;
    public double gorny_prog;

    public Alert(double dolny, double gorny)
    {
        dolny_prog = dolny;
        gorny_prog = gorny;
    }

    public bool Ostrzezenie(Reading odczyt)
    {
        if (odczyt.temperatura < dolny_prog)
        {
            Console.WriteLine($"!!! ALERT OSTRZEZENIE !!! Za zimno! {odczyt.temperatura}°C (ponizej {dolny_prog}°C)");
            return true;
        }
        else if (odczyt.temperatura > gorny_prog)
        {
            Console.WriteLine($"!!! ALERT OSTRZEZENIE !!! Za goraco! {odczyt.temperatura}°C (powyzej {gorny_prog}°C)");
            return true;
        }
        else
        {
            Console.WriteLine($"Temperatura {odczyt.temperatura}°C - OK");
            return false;
        }
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("=== APLIKACJA MONITORINGU TEMPERATURY ===\n");


        Sensor s1 = new Sensor("C01", "Piwnica");
        Sensor s2 = new Sensor("C02", "Kuchnia");
        Sensor s3 = new Sensor("C03", "Korytarz");



        Alert alarm = new Alert(15, 25);

        List<Reading> historia = new List<Reading>();

        Console.WriteLine("--- Wykonywanie odczytów z pomieszczeń ---\n");

        double t1 = s1.Mierz();
        Reading r1 = new Reading(s1, t1);
        historia.Add(r1);
        r1.Info();
        alarm.Ostrzezenie(r1);
        Console.WriteLine();

        double t2 = s2.Mierz();
        Reading r2 = new Reading(s2, t2);
        historia.Add(r2);
        r2.Info();
        alarm.Ostrzezenie(r2);
        Console.WriteLine();

        double t3 = s3.Mierz();
        Reading r3 = new Reading(s3, t3);
        historia.Add(r3);
        r3.Info();
        alarm.Ostrzezenie(r3);
        Console.WriteLine();

        double t4 = s1.Mierz();
        Reading r4 = new Reading(s1, t4);
        historia.Add(r4);
        r4.Info();
        alarm.Ostrzezenie(r4);
        Console.WriteLine("(Uwaga: to drugi pomiar z tego samego czujnika)\n");

        Console.WriteLine("\n=== HISTORIA WSZYSTKICH ODCZYTÓW ===");
        for (int i = 0; i < historia.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {historia[i].czas:HH:mm:ss} - {historia[i].sensor.nazwa}: {historia[i].temperatura}°C");
        }

        Console.WriteLine($"\nŁączna liczba odczytów: {historia.Count}");
        Console.WriteLine("\n=== KONIEC ===");
        Console.ReadKey();
    }
}
