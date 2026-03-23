Console.WriteLine("Klasa punkt");
Punkt p1 = new Punkt(2, 3);
p1.Wyswietl();
p1.Przesun(1, 2);
p1.Wyswietl();
p1.CofnijPrzesun();
p1.Wyswietl();
p1.Przesun(2, 3);
p1.Wyswietl();
p1.CofnijPrzesun();
p1.Wyswietl();
p1.CofnijPrzesun();

Console.WriteLine("\nKlasa trójkąt");
Trojkat t1 = new Trojkat(3d);
Console.WriteLine("Wysokość trójkąta wynosi {0}", t1.Wysokosc);
Console.WriteLine("Bok trójkąta wynosi: {0}", t1.Bok);
Console.WriteLine("Pole trójkąta wynosi: {0}", t1.Pole());

Console.WriteLine("\nKlasa prostokąt");
Prostokat[] Tablica = new Prostokat[4];
Tablica[0] = new Prostokat(2.5, 3.5);
Tablica[1] = new Prostokat(1.5, 4.5);
Tablica[2] = new Prostokat(3.5, 3.5);
Tablica[3] = new Prostokat(0.5, 12d);
foreach (Prostokat pr1 in Tablica)
    pr1.Prezentuj();
Console.WriteLine("Powierzchnia największego prostokąta wynosi: {0}",
    Prostokat.Najwiekszy(Tablica));

Console.WriteLine("\nKlasa Student");
Student st1 = new Student("Ola", 14, "Liceum nr 2");
st1.DaneStudenta();
st1.ZmienSzkole("Liceum nr 25");
st1.DaneStudenta();