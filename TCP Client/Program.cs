using System.Net;
using System.Net.Sockets;
using System.Text.Json;

var client = new TcpClient();
client.Connect(IPAddress.Loopback, 27001);

var stream = client.GetStream();
var bw = new BinaryWriter(stream);
var br = new BinaryReader(stream);

Command command = null!;
ConsoleKeyInfo key;
int count = 0;

List<string> menuItems =
[
    "Get All",
    "Post Car",
    "Put Car",
    "Delete Car",
    "Exit"
];

void PrintMenu()
{
    Console.Clear();
    for (int i = 0; i < menuItems.Count; i++)
    {
        if (i == count % menuItems.Count)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"> {menuItems[i]}");
            Console.ResetColor();
        }
        else Console.WriteLine(menuItems[i]);
    }
}

PrintMenu();

while (true)
{
    key = Console.ReadKey(true);
    switch (key.Key)
    {
        case ConsoleKey.UpArrow:
            count--;
            break;
        case ConsoleKey.DownArrow:
            count++;
            break;

        case ConsoleKey.RightArrow:
        case ConsoleKey.Enter:

            if (count == 0)
            {
                command = new Command { Action = "Get" };
            }
            else if (count == 1)
            {
                Console.Write("Model: ");
                string model = Console.ReadLine()!;
                Console.Write("Color: ");
                string color = Console.ReadLine()!;
                Console.Write("Year: ");
                int year = int.Parse(Console.ReadLine()!);

                command = new Command
                {
                    Action = "Post",
                    Car = new Car { Model = model, Color = color, Year = year }
                };
            }
            else if (count == 2) 
            {
                Console.Write("Id to update: ");
                int id = int.Parse(Console.ReadLine()!);
                Console.Write("New Model: ");
                string model = Console.ReadLine()!;
                Console.Write("New Color: ");
                string color = Console.ReadLine()!;
                Console.Write("New Year: ");
                int year = int.Parse(Console.ReadLine()!);

                command = new Command
                {
                    Action = "Put",
                    Car = new Car { Id = id, Model = model, Color = color, Year = year }
                };
            }
            else if (count == 3)
            {
                Console.Write("Id to delete: ");
                int id = int.Parse(Console.ReadLine()!);

                command = new Command
                {
                    Action = "Delete",
                    Car = new Car { Id = id }
                };
            }
            else if (count == 4) return;

            string json = JsonSerializer.Serialize(command);
            bw.Write(json);

            string response = br.ReadString();
            if (command.Action=="Get")
            {
                var cars = JsonSerializer.Deserialize<List<Car>>(response);
                Console.WriteLine("Cars from Server: ");
                foreach (var car in cars)
                {
                    Console.WriteLine($"{car.Id} - {car.Model} - {car.Color} - {car.Year}");

                }
            }
            else
            {
                Console.WriteLine(response);
            }

            Console.WriteLine("Press any key to return to menu...");
            Console.ReadKey();
            break;
    }

    if (count < 0) count = menuItems.Count - 1;
    PrintMenu();
}
