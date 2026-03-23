class Figura
{
    double _a;
    double _b;
    double _c;
    public double Parametr1 { set => _a = value; }
    public Figura(double a)
    {
        _a = a;
    }
    public Figura(double a, double b)
    {
        _a = a;
        _b = b;
    }
    public Figura(double a, double b, double c)
    {
        _a = a;
        _b = b;
        _c = c;
    }
    public Figura(Figura f)
    {
        _a = f._a;
        _b = f._b;
        _c = f._c;
    }
    public double ObliczObwod()
    {
        if (_b != 0d && _c != 0d)
            return _a + _b + _c;
        else if (_b != 0d)
            return _a + _b;
        else
            return 2d * Math.PI * _a;
    }
}