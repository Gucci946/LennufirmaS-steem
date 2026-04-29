using System;

class Eralennuk : Lennuk, ILendav
{
    public string OmanikiNimi { get; set; }
    public bool LuksusKlass { get; set; }

    public Eralennuk(string mudel, string registreering, int kiirus, int aasta,
                     int maht, string omanikiNimi, bool luksusKlass, DateTime viimaneHooldus)
        : base(mudel, registreering, kiirus, aasta, maht, viimaneHooldus)
    {
        if (maht < 1 || maht > 20)
            throw new ArgumentException("Eralennuki reisijatemaht peab olema 1–20!");
        OmanikiNimi = omanikiNimi;
        LuksusKlass = luksusKlass;
    }

    public void Stardi(string sihtkoht)
    {
        if (OnOhus)
        {
            Console.WriteLine("  [!] Lennuk on juba õhus!");
            return;
        }
        OnOhus = true;
        string tyyp = LuksusKlass ? "LUKSUS-ERALENNUK" : "Eralennuk";
        Console.WriteLine($"\n  {tyyp} [{Registreering}] väljub");
        Console.WriteLine($"  Omanik: {OmanikiNimi} | Sihtkoht: {sihtkoht}");
        ArvetaLennutunnid(1.5);
    }

    public void Maandu(string lennujaam)
    {
        if (!OnOhus)
        {
            Console.WriteLine("  [!] Lennuk on juba maa peal!");
            return;
        }
        OnOhus = false;
        Console.WriteLine($"\n  Eralennuk {Registreering} maandus: {lennujaam}");
        Console.WriteLine($"  Omanik {OmanikiNimi} saabub kohale.");
    }

    public string GetLenduStatus() =>
        OnOhus ? $"{Registreering} on praegu õhus." : $"{Registreering} on maa peal.";

    public override string GetInfo()
    {
        string luksus = LuksusKlass ? "JAH" : "EI";
        return $"ERALENNUK | {Mudel} [{Registreering}] | Omanik: {OmanikiNimi} | " +
               $"Luksus: {luksus} | Reisijaid: {ReisijateMaht} | Tootmisaasta: {TootmisAasta}";
    }
}
