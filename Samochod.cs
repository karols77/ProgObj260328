class Samochod
{
    string _model;
    double _pojemnosc;
    double _benzyna;
    public Samochod(string model, double pojemnosc, double benzyna)
    {
        _model = model;
        _pojemnosc = pojemnosc;
        _benzyna = benzyna;
    }
    public void Tankuj(double benzyna)
    {
        _benzyna += benzyna;
        Console.WriteLine("Zatankowano {0}l, stan baku {1}", benzyna, _benzyna);
    }
    public void Jedz(double odleglosc)
    {
        _benzyna -= 0.06 * odleglosc;
        Console.WriteLine("Przejechano {0}km, pozostałow w baku {1}", odleglosc, _benzyna);
    }
}