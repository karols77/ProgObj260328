class Student
{
    string _imie;
    int _wiek;
    string _szkola;
    public Student(string imie, int wiek, string szkola)
    {
        _imie = imie;
        _wiek = wiek;
        _szkola = szkola;
    }
    public void ZmienSzkole(string szkola)
    {
        _szkola = szkola;
    }
    public void DaneStudenta()
    {
        Console.WriteLine("Dane studenta:\n--------------------------------");
        Console.WriteLine("Imię: {0}", _imie);
        Console.WriteLine("Wiek: {0}", _wiek);
        Console.WriteLine("Szkoła: {0}", _szkola);
    }
}