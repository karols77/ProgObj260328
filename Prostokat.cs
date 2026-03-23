class Prostokat
{
    double dlugosc;
    double szerokosc;
    double Powierzchnia()
    {
        return dlugosc * szerokosc;
    }
    double Obwod()
    {
        return 2d * dlugosc + 2d * szerokosc;
    }
    public Prostokat(double dlugosc, double szerokosc)
    {
        this.dlugosc = dlugosc;
        this.szerokosc = szerokosc;
    }
    public void Prezentuj()
    {
        Console.WriteLine("Powierzchnia prostokąta wynosi: {0}", Powierzchnia());
        Console.WriteLine("Obwód prostokąta wynosi: {0}", Obwod());
    }
    static public double Najwiekszy(Prostokat[] Tablica)
    {
        double powierzchnia = 0d;
        foreach (Prostokat pr1 in Tablica)
            if (powierzchnia < pr1.Powierzchnia())
                powierzchnia = pr1.Powierzchnia();
        return powierzchnia;        
    }
}