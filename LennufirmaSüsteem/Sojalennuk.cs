using System;

class Sojalennuk : Lennuk, ILendav
{
    public string Klassifikatsioon { get; set; }
    public string Relvastus { get; set; }
    private static readonly string Salasona = "TOP_SECRET_2024";

    public Sojalennuk(string mudel, string registreering, int kiirus, int aasta,
                      string klassifikatsioon, string relvastus, DateTime viimaneHooldus)
        : base(mudel, registreering, kiirus, aasta, 1, viimaneHooldus)
    {
        Klassifikatsioon = klassifikatsioon;
        Relvastus = relvastus;
    }

    public void Stardi(string sihtkoht)
    {
        if (OnOhus)
        {
            Console.WriteLine("  [!] Lennuk on juba õhus!");
            return;
        }
        Console.Write("\n  Sisesta salasõna: ");
        string sisend = Console.ReadLine();
        if (sisend != Salasona)
        {
            Console.WriteLine("  [KEELATUD] Vale salasõna! Lend tühistatud.");
            return;
        }
        OnOhus = true;
        Console.WriteLine($"  [LUBATUD] {Klassifikatsioon} {Mudel} [{Registreering}] väljub → {sihtkoht}");
        Console.WriteLine($"  Relvastus: {Relvastus} | Maksimaalkiirus: {Maksimaalkiirus} km/h");
        ArvetaLennutunnid(1.0);
    }

    public void Maandu(string lennujaam)
    {
        if (!OnOhus)
        {
            Console.WriteLine("  [!] Lennuk on juba maa peal!");
            return;
        }
        OnOhus = false;
        Console.WriteLine($"\n  Sõjalennuk {Registreering} naasis baasi: {lennujaam}");
    }

    public string GetLenduStatus() =>
        OnOhus ? $"{Registreering} on praegu missioonil." : $"{Registreering} on baasis.";

    public override string GetInfo()
    {
        return $"SÕJALENNUK | {Klassifikatsioon} | {Mudel} [{Registreering}] | " +
               $"Relvastus: {Relvastus} | Kiirus: {Maksimaalkiirus} km/h | Tootmisaasta: {TootmisAasta}";
    }
}
