using System;
using System.Collections.Generic;

class Program
{
    static List<Lennuk> flott = new List<Lennuk>();

    static void Main(string[] args)
    {
        // Vaikimisi andmed demonstratsiooniks
        flott.Add(new Reisilennuk("Boeing 737", "ES-ABC", 842, 2015, 189,
            "Ryanair", 12, new DateTime(2023, 6, 1)));
        flott.Add(new Reisilennuk("Airbus A320", "ES-XYZ", 833, 2019, 180,
            "Lufthansa", 20, new DateTime(2024, 1, 15)));
        flott.Add(new Kaubalennuk("Boeing 747F", "ES-CGO", 988, 2010,
            100000, 75000, new DateTime(2022, 11, 20)));
        flott.Add(new Eralennuk("Cessna Citation", "ES-PVT", 700, 2020,
            8, "Elon Musk", true, new DateTime(2024, 3, 10)));
        flott.Add(new Sojalennuk("F-16 Fighting Falcon", "EE-001", 2120, 2005,
            "Hävitaja", "AIM-120 AMRAAM", new DateTime(2023, 9, 5)));

        // Lisame mõned lennutunnid
        flott[0].ArvetaLennutunnid(480);
        flott[2].ArvetaLennutunnid(520);

        bool tootan = true;
        while (tootan)
        {
            Console.Clear();
            Console.WriteLine("╔══════════════════════════════════════╗");
            Console.WriteLine("║      LENNUFIRMA HALDUSSÜSTEEM        ║");
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine("║  1. Lisa uus lennuk                  ║");
            Console.WriteLine("║  2. Kuva kogu flott                  ║");
            Console.WriteLine("║  3. Simulleeri lend (Stardi+Maandu)  ║");
            Console.WriteLine("║  4. Kuva ainult õhus olevad          ║");
            Console.WriteLine("║  5. Otsi registreeringuga            ║");
            Console.WriteLine("║  6. Hoolduse kontroll                ║");
            Console.WriteLine("║  7. Välju                            ║");
            Console.WriteLine("╚══════════════════════════════════════╝");
            Console.Write("\nVali: ");
            string valik = Console.ReadLine();

            switch (valik)
            {
                case "1": LisaLennuk(); break;
                case "2": KuvaFlott(); break;
                case "3": SimulleeriLend(); break;
                case "4": KuvaOhusOlevad(); break;
                case "5": OtsiRegistreeringuga(); break;
                case "6": HooldusKontroll(); break;
                case "7": tootan = false; break;
                default:
                    Console.WriteLine("\n[!] Vale valik!");
                    Paus();
                    break;
            }
        }
        Console.WriteLine("\nProgramm lõpetab tööd. Head lendu!");
    }

    static void LisaLennuk()
    {
        Console.Clear();
        Console.WriteLine("=== LISA UUS LENNUK ===");
        Console.WriteLine("1. Reisilennuk");
        Console.WriteLine("2. Kaubalennuk");
        Console.WriteLine("3. Eralennuk");
        Console.WriteLine("4. Sõjalennuk");
        Console.Write("Tüüp: ");
        string tyyp = Console.ReadLine();

        try
        {
            Console.Write("Mudel: ");
            string mudel = Console.ReadLine();

            Console.Write("Registreering: ");
            string reg = Console.ReadLine();

            Console.Write("Maksimaalkiirus (km/h): ");
            if (!int.TryParse(Console.ReadLine(), out int kiirus))
                throw new ArgumentException("Kiirus peab olema täisarv!");

            Console.Write("Tootmisaasta: ");
            if (!int.TryParse(Console.ReadLine(), out int aasta))
                throw new ArgumentException("Aasta peab olema täisarv!");

            Console.Write("Viimase hoolduse kuupäev (pp.kk.aaaa): ");
            if (!DateTime.TryParseExact(Console.ReadLine(), "dd.MM.yyyy",
                null, System.Globalization.DateTimeStyles.None, out DateTime hooldus))
                throw new ArgumentException("Vale kuupäeva formaat! Kasuta pp.kk.aaaa");

            switch (tyyp)
            {
                case "1":
                    Console.Write("Reisijatemaht: ");
                    if (!int.TryParse(Console.ReadLine(), out int maht))
                        throw new ArgumentException("Maht peab olema täisarv!");
                    Console.Write("Lennufirma: ");
                    string firma = Console.ReadLine();
                    Console.Write("Äriklassi kohti: ");
                    if (!int.TryParse(Console.ReadLine(), out int ari))
                        throw new ArgumentException("Arv peab olema täisarv!");
                    flott.Add(new Reisilennuk(mudel, reg, kiirus, aasta, maht, firma, ari, hooldus));
                    break;

                case "2":
                    Console.Write("Makskoormus (kg): ");
                    if (!double.TryParse(Console.ReadLine(), out double maxk))
                        throw new ArgumentException("Koormus peab olema arv!");
                    Console.Write("Praegune koormus (kg): ");
                    if (!double.TryParse(Console.ReadLine(), out double praek))
                        throw new ArgumentException("Koormus peab olema arv!");
                    flott.Add(new Kaubalennuk(mudel, reg, kiirus, aasta, maxk, praek, hooldus));
                    break;

                case "3":
                    Console.Write("Reisijatemaht (1-20): ");
                    if (!int.TryParse(Console.ReadLine(), out int emaht))
                        throw new ArgumentException("Maht peab olema täisarv!");
                    Console.Write("Omaniku nimi: ");
                    string omanik = Console.ReadLine();
                    Console.Write("Luksusklass? (j/e): ");
                    bool luks = Console.ReadLine()?.ToLower() == "j";
                    flott.Add(new Eralennuk(mudel, reg, kiirus, aasta, emaht, omanik, luks, hooldus));
                    break;

                case "4":
                    Console.Write("Klassifikatsioon (Hävitaja/Pommitaja/Luure): ");
                    string klass = Console.ReadLine();
                    Console.Write("Relvastus: ");
                    string relv = Console.ReadLine();
                    flott.Add(new Sojalennuk(mudel, reg, kiirus, aasta, klass, relv, hooldus));
                    break;

                default:
                    Console.WriteLine("[!] Vale lennukitüüp.");
                    break;
            }

            Console.WriteLine("\n[OK] Lennuk lisatud!");
        }
        catch (Exception e)
        {
            Console.WriteLine($"\n[VIGA] {e.Message}");
        }
        Paus();
    }

    static void KuvaFlott()
    {
        Console.Clear();
        Console.WriteLine("=== KOGU FLOTT ===\n");
        if (flott.Count == 0)
        {
            Console.WriteLine("Flott on tühi.");
        }
        else
        {
            foreach (Lennuk l in flott)
            {
                Console.WriteLine(l.GetInfo());
                Console.WriteLine(new string('-', 70));
            }
        }
        Paus();
    }

    static void SimulleeriLend()
    {
        Console.Clear();
        Console.WriteLine("=== SIMULLEERI LEND ===\n");
        KuvaLoetelund();

        Console.Write("\nVali lennuki number: ");
        if (!int.TryParse(Console.ReadLine(), out int nr) || nr < 1 || nr > flott.Count)
        {
            Console.WriteLine("[!] Vale number!");
            Paus();
            return;
        }

        Lennuk valitud = flott[nr - 1];
        if (valitud is ILendav lendav)
        {
            Console.Write("Sihtkoht: ");
            string sihtkoht = Console.ReadLine();
            lendav.Stardi(sihtkoht);

            Console.Write("\nMaandumislennujaam: ");
            string jaam = Console.ReadLine();
            lendav.Maandu(jaam);
        }
        else
        {
            Console.WriteLine("[!] See lennuk ei toeta lendu.");
        }
        Paus();
    }

    static void KuvaOhusOlevad()
    {
        Console.Clear();
        Console.WriteLine("=== PRAEGU ÕHUS ===\n");
        bool leitud = false;
        foreach (Lennuk l in flott)
        {
            if (l.OnOhus)
            {
                Console.WriteLine(l.ToString());
                leitud = true;
            }
        }
        if (!leitud) Console.WriteLine("Ükski lennuk ei ole praegu õhus.");
        Paus();
    }

    static void OtsiRegistreeringuga()
    {
        Console.Clear();
        Console.WriteLine("=== OTSI REGISTREERINGUGA ===\n");
        Console.Write("Sisesta registreering: ");
        string otsing = Console.ReadLine()?.ToUpper();
        bool leitud = false;
        foreach (Lennuk l in flott)
        {
            if (l.Registreering.ToUpper() == otsing)
            {
                Console.WriteLine("\nLeitud:");
                Console.WriteLine(l.GetInfo());
                if (l is ILendav lendav)
                    Console.WriteLine(lendav.GetLenduStatus());
                leitud = true;
                break;
            }
        }
        if (!leitud) Console.WriteLine("[!] Registreeringuga lennukit ei leitud.");
        Paus();
    }

    static void HooldusKontroll()
    {
        Console.Clear();
        Console.WriteLine("=== HOOLDUSE KONTROLL ===");
        foreach (Lennuk l in flott)
        {
            l.KontrolliHooldus();
        }
        Paus();
    }

    static void KuvaLoetelund()
    {
        for (int i = 0; i < flott.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {flott[i].Registreering} — {flott[i].Mudel}");
        }
    }

    static void Paus()
    {
        Console.WriteLine("\nVajuta ENTER jätkamiseks...");
        Console.ReadLine();
    }
}
