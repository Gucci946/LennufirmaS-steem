using System;

abstract class Lennuk
{
    private string _mudel;
    private string _registreering;
    private int _maksimaalkiirus;
    private int _tootmisAasta;
    private int _reisijateMaht;
    private bool _onOhus;
    private int _kytus;
    private double _lennutunnid;
    private DateTime _viimaneHooldus;

    public string Mudel
    {
        get => _mudel;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Mudel ei tohi olla tühi!");
            _mudel = value;
        }
    }

    public string Registreering
    {
        get => _registreering;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Registreering ei tohi olla tühi!");
            _registreering = value;
        }
    }

    public int Maksimaalkiirus
    {
        get => _maksimaalkiirus;
        set
        {
            if (value < 1 || value > 3500)
                throw new ArgumentException("Kiirus peab olema vahemikus 1–3500 km/h!");
            _maksimaalkiirus = value;
        }
    }

    public int TootmisAasta
    {
        get => _tootmisAasta;
        set
        {
            if (value < 1903 || value > DateTime.Now.Year)
                throw new ArgumentException($"Tootmisaasta peab olema 1903–{DateTime.Now.Year}!");
            _tootmisAasta = value;
        }
    }

    public int ReisijateMaht
    {
        get => _reisijateMaht;
        set
        {
            if (value < 1 || value > 850)
                throw new ArgumentException("Reisijatemaht peab olema 1–850!");
            _reisijateMaht = value;
        }
    }

    public bool OnOhus
    {
        get => _onOhus;
        protected set => _onOhus = value;
    }

    public int Kytus
    {
        get => _kytus;
        protected set => _kytus = value;
    }

    public double Lennutunnid
    {
        get => _lennutunnid;
        protected set => _lennutunnid = value;
    }

    public DateTime ViimaneHooldus
    {
        get => _viimaneHooldus;
        set
        {
            if (value > DateTime.Now)
                throw new ArgumentException("Hoolduse kuupäev ei saa olla tulevikus!");
            if (value.Year < _tootmisAasta)
                throw new ArgumentException("Hoolduse kuupäev ei saa olla enne tootmisaastat!");
            _viimaneHooldus = value;
        }
    }

    public Lennuk(string mudel, string registreering, int kiirus, int aasta, int maht, DateTime viimaneHooldus)
    {
        Mudel = mudel;
        Registreering = registreering;
        Maksimaalkiirus = kiirus;
        TootmisAasta = aasta;
        ReisijateMaht = maht;
        _onOhus = false;
        _kytus = 0;
        _lennutunnid = 0;
        _viimaneHooldus = viimaneHooldus;
    }

    public abstract string GetInfo();

    public virtual void Tankla(int liitrid)
    {
        if (liitrid <= 0)
        {
            Console.WriteLine("  [!] Liitrite arv peab olema positiivne!");
            return;
        }
        _kytus += liitrid;
        Console.WriteLine($"  Tankitud {liitrid} liitrit. Kokku kütust: {_kytus} l");
    }

    public void ArvetaLennutunnid(double tunnid)
    {
        if (tunnid <= 0)
        {
            Console.WriteLine("  [!] Lennutundide arv peab olema positiivne!");
            return;
        }
        _lennutunnid += tunnid;
    }

    public void KontrolliHooldus()
    {
        double paevadPealeHoolduse = (DateTime.Now - _viimaneHooldus).TotalDays;
        Console.WriteLine($"\n  --- Hoolduse kontroll: {Registreering} ---");
        Console.WriteLine($"  Lennutunde kokku: {_lennutunnid:F1} h");
        Console.WriteLine($"  Viimane hooldus: {_viimaneHooldus:dd.MM.yyyy} ({(int)paevadPealeHoolduse} päeva tagasi)");

        if (_lennutunnid >= 500)
            Console.WriteLine("  [!] HOIATUS: Lennuk vajab kohest tehnilist ülevaatust! (500+ lennutundi)");
        else if (_lennutunnid >= 400)
            Console.WriteLine("  [~] Lähiajal vajab hooldust (400+ lennutundi).");
        else
            Console.WriteLine("  [OK] Lennuk on heas tehniline seisukorras.");
    }

    public override string ToString()
    {
        string staatus = _onOhus ? "Õhus" : "Maa peal";
        return $"[{Registreering}] {Mudel} ({TootmisAasta}) | {staatus} | Kiirus: {Maksimaalkiirus} km/h | Reisijaid: {ReisijateMaht}";
    }
}
