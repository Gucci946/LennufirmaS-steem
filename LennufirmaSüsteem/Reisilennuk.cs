using System;

class Reisilennuk : Lennuk, ILendav
{
    public string Lennufirma { get; set; }
    public int AriKlassKohtad { get; set; }

    public Reisilennuk(string mudel, string registreering, int kiirus, int aasta,
                       int maht, string lennufirma, int ariKlassKohtad, DateTime viimaneHooldus)
        : base(mudel, registreering, kiirus, aasta, maht, viimaneHooldus)
    {
        Lennufirma = lennufirma;
        AriKlassKohtad = ariKlassKohtad;
    }

    public void Stardi(string sihtkoht)
    {
        if (OnOhus)
        {
            Console.WriteLine("  [!] Lennuk on juba õhus!");
            return;
        }
        OnOhus = true;
        Random rnd = new Random();
        int varat = rnd.Next(1, 30);
        Console.WriteLine($"\n  ✈  {Lennufirma} lend väravast {varat} → {sihtkoht}");
        Console.WriteLine($"     Lennuk: {Mudel} [{Registreering}]");
        Console.WriteLine($"     Äriklass: {AriKlassKohtad} kohta | Turistiklass: {ReisijateMaht - AriKlassKohtad} kohta");
        ArvetaLennutunnid(2.5);
    }

    public void Maandu(string lennujaam)
    {
        if (!OnOhus)
        {
            Console.WriteLine("  [!] Lennuk on juba maa peal!");
            return;
        }
        OnOhus = false;
        Console.WriteLine($"\n  Reisilennuk {Registreering} maandus lennujaamas: {lennujaam}");
        Console.WriteLine($"  Tere tulemast! {Lennufirma} soovib head päeva.");
    }

    public string GetLenduStatus() =>
        OnOhus ? $"{Registreering} on praegu õhus." : $"{Registreering} on maa peal.";

    public override string GetInfo()
    {
        return $"REISILENNUK | {Lennufirma} | {Mudel} [{Registreering}] | " +
               $"Reisijaid: {ReisijateMaht} | Äriklass: {AriKlassKohtad} kohta | " +
               $"Kiirus: {Maksimaalkiirus} km/h | Tootmisaasta: {TootmisAasta}";
    }
}
