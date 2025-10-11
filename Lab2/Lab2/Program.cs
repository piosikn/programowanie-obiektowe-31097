/*
Car car1 = new Car(model:"Sedan",year:2005);
Car car2 = new Car(model:"Combi",year:2008);
Car car3 = new Car(model:"SUV",year:2010);

car1.ShowMe();
car2.ShowMe();
car3.ShowMe();

Console.WriteLine("Twoje auto: {0}", car1.Model);
class Car
{
    string model;
    int year;

    public string Model
    {
        get { return model; }
    }

    public int Year
    {
        get { return year; }
    }
    public Car(string model, int year)
    {
        this.model = model;
        this.year = year;
    }
    public void ShowMe()
    {
        Console.WriteLine($"Nadwozie: {model}, Rok: {year}");
    }
}
*/

Osoba osoba1 = new Osoba(imie:"Tomek",wiek:12);
Osoba osoba2 = new Osoba(imie:"Jan",wiek:14);
Osoba osoba3 = new Osoba(imie:"Tadeusz",wiek:18);

osoba1.PrzedstawSie();
osoba2.PrzedstawSie();
osoba3.PrzedstawSie();
class Osoba
{
    string imie;
    int wiek;

    
    public Osoba(string imie, int wiek)
    {
        this.imie = imie;
        this.wiek = wiek;
    }
    public void PrzedstawSie()
    {
        Console.WriteLine($"Mam na imię {imie} i mam {wiek} lat.");
    }
    
}