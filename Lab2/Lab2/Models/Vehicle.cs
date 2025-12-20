namespace Lab2.Models;

public abstract class Vehicle
{
    string model;
    string color;
    int year;

    public string Model
    {
        get { return model; }
    }

    public int Year
    {
        get { return year; }
    }
    
    public string Color
    {
        get { return color; }
    }
    public Vehicle(string model, int year, string color)
    {
        this.model = model;
        this.year = year;
        this.color = color;
    }

    public virtual void ShowMe()
    {
        Console.WriteLine($"Model: {model}\nYear: {year}\nColor: {color}");
    }

    public virtual void UpdateColor()
    {
        Console.WriteLine("Podaj kolor: ");
        var color = Console.ReadLine();
        if (color != null)
        {
            this.color = color;
        }
    }
}