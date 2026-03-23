class Trojkat
{
    //Definicja zmiennych
    public double Bok;
    public readonly double Wysokosc;
    public Trojkat(double bok)
    {
        Bok = bok;
        Wysokosc = Bok * Math.Cos(Math.PI / 3d);
    }
    public double Pole()
    {
        return 0.25 * Bok * Wysokosc;
    }
}