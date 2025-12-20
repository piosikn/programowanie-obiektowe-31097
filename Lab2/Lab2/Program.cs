using Lab2.Models;
using Newtonsoft.Json;

var path = Path.Combine(Directory.GetCurrentDirectory(), "data.json");
var txt = File.ReadAllText(path);
var data = JsonConvert.DeserializeObject<List<Car>>(txt);


bool continueApp = true;
do
{
    Console.WriteLine("Wybierz opcję z menu: ");
    Console.WriteLine("1. Lista pojazdów");
    Console.WriteLine("2. Dodaj pojazd");
    Console.WriteLine("3. Usuń pojazd");
    Console.WriteLine("4. Edytuj kolor pojazdu");
    Console.WriteLine("0. Exit");
    
    var option = Console.ReadLine();
    switch (option)
    {
        case "1":
            for (int i = 0; i < data.Count; i++)
            {
                Console.WriteLine("ID: {0}",i);
                data[i].ShowMe();
            }
            break;
        case "2":
            AddCar();
            break;
        case "3":
            RemoveCar();
            break;
        case "4":
            UpdateColor();
            break;
        case "0":
            continueApp = false;
            break;
        default:
            Console.WriteLine("Nieznana opcja.");
            break;
    }
    Console.Write("\n");
} while (continueApp);


void AddCar()
{
    Console.WriteLine("Podaj model: ");
    var model = Console.ReadLine();
    Console.WriteLine("Podaj kolor: ");
    var color = Console.ReadLine();
    Console.WriteLine("Podaj rok: "); 
    var success = int.TryParse(Console.ReadLine(), out int year);
    if (!success || model == null || color == null)
    {
        Console.WriteLine("Niepoprawne dane.");
        return;
    }

    data.Add(new Car(model,year, color));
}

void RemoveCar()
{
    Console.WriteLine("Podaj id pojazdu: "); 
    var success = int.TryParse(Console.ReadLine(), out int vehicle_id);
    if (!success)
    {
        Console.WriteLine("Niepoprawne dane.");
        return;   
    }
    
    data.Remove(data[vehicle_id]);
}

void UpdateColor()
{
    Console.WriteLine("Podaj id pojazdu: "); 
    var success = int.TryParse(Console.ReadLine(), out int vehicle_id);
    if (!success)
    {
        Console.WriteLine("Niepoprawne dane.");
        return;   
    }
    data[vehicle_id].UpdateColor();
}
4

var json = JsonConvert.SerializeObject(data);
File.WriteAllText(path, json);