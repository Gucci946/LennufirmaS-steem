using System;

class Kaubalennuk : Lennuk, ILendav
{
    private double _maksKoormus;
    private double _praeguneKoormus;

    public double MaksKoormus => _maksKoormus;

    public double PraeguneKoormus
    {
        get => _praeguneKoormus;
        set
        {
            if (value < 0)
                throw new ArgumentException("Koormus ei saa olla negatiivne!");
            if (value > _maksKoormus)
                throw new ArgumentException($"Koormus ({value} kg) ületab maksimumi ({_maksKoormus} kg)!");
            _praeguneKoormus = value;
        }
    }

    public Kaubalennuk(string mudel, string registreering, int kiirus, int aasta,
                       double maksKoormus, double praeguneKoormus, DateTime viimaneHooldus)
        : base(mudel, registreering, kiirus, aasta, 3, viimaneHooldus)
    {
        _maksKoormus = maksKoormus;
        _praeguneKoormus = 0;
        PraeguneKoormus = praeguneKoormus;
    }

    public void Stardi(string sihtkoht)
    {
        if (OnOhus)
        {
            Console.WriteLine("  [!] Lennuk on juba õhus!");
            return;
        }
        OnOhus = true;
        Console.WriteLine($"\n  Kaubalennuk [{Registreering}] väljub → {sihtkoht}");
        Console.WriteLine($"  Kauba koormus: {_praeguneKoormus} kg / {_maksKoormus} kg");
        ArvetaLennutunnid(3.0);
    }

    public void Maandu(string lennujaam)
    {
        if (!OnOhus)
        {
            Console.WriteLine("  [!] Lennuk on juba maa peal!");
            return;
        }
        OnOhus = false;
        Console.WriteLine($"\n  Kaubalennuk {Registreering} maandus: {lennujaam}");
        Console.WriteLine($"  --- KAUBADEKLARATSIOON ---");
        Console.WriteLine($"  Lennuk:  {Mudel}");
        Console.WriteLine($"  Koormus: {_praeguneKoormus} kg");
        Console.WriteLine($"  Sihtkoha toll: palun esitage dokumendid.");
    }

    public string GetLenduStatus() =>
        OnOhus ? $"{Registreering} on praegu õhus." : $"{Registreering} on maa peal.";

    public override string GetInfo()
    {
        return $"KAUBALENNUK | {Mudel} [{Registreering}] | " +
               $"Koormus: {_praeguneKoormus}/{_maksKoormus} kg | " +
               $"Kiirus: {Maksimaalkiirus} km/h | Tootmisaasta: {TootmisAasta}";
    }

    public override void Tankla(int liitrid)
    {
        Console.WriteLine("  [Kaubalennuk] Eritankimine käivitatud...");
        base.Tankla(liitrid);
    }
}
