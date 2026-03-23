using System.Security.Cryptography.X509Certificates;

class Punkt
{
    //Deklaracja zmiennych
    int _x;
    int _y;
    int _dx;
    int _dy;
    public Punkt(int x, int y)
    {
        _x = x;
        _y = y;
    }
    public void Wyswietl()
    {
        Console.WriteLine("x={0}, y={1}", _x, _y);
    }
    public void Przesun(int dx, int dy)
    {
        _x += dx;
        _y += dy;
        _dx = dx;
        _dy = dy;
    }
    public void CofnijPrzesun()
    {
        _x -= _dx;
        _y -= _dy;
    }
}