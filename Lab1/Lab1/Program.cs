// See https://aka.ms/new-console-template for more information

//Zadanie 1

/* 
const string userPassword = "admin123";

while (true)
{
    Console.Write("Podaj hasło: ");
    string userInput =  Console.ReadLine();

    if (userInput == userPassword)
    {
        break;
    }
}
*/

//Zadanie 2

/*
int number = 0;

while (true)
{
    Console.Write("Podaj liczbę większą od zera: ");
    var userInput =  Console.ReadLine();
    
    var success = int.TryParse(userInput, out number);

    if (!success)
    {
        Console.WriteLine("Musisz podać liczbę!");
        continue;
    }
    
    if (number > 0)
    {
        break;
    }
    else
    {
        Console.WriteLine("Musisz podać liczbę większą od zera!");
    }
}
*/

//Zadanie 3

/*
string[] cities = {"Poznań", "Wrocław", "Kraków", "Warszawa", "Katowice"};
foreach (var city in cities)
{
    Console.WriteLine(city);
}
*/