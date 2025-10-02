using System.Net;
using System.Net.Sockets;
using System.Text.Json;

var listener = new TcpListener(IPAddress.Loopback, 27001);
listener.Start();

while (true)
{
    var client = listener.AcceptTcpClient();
    var stream = client.GetStream();
    var br = new BinaryReader(stream);
    var bw = new BinaryWriter(stream);
    using var db = new AppDbContext();

    while (true)
    {
        var input = br.ReadString();
        Console.WriteLine("raw json: " + input);

        var command = JsonSerializer.Deserialize<Command>(input);

        if (command == null) continue;

        switch (command.Action)
        {
            case "Get":
                command.Get();
                var cars = db.Cars.ToList();
                var carsJson = JsonSerializer.Serialize(cars);
                bw.Write(carsJson);

                break;
            case "Post":
                command.Post();
                bw.Write($"Car added: {command.Car.Model}");
                break;
            case "Put":
                command.Put(command.Car.Id);
                bw.Write($"Car updated: {command.Car.Id}");
                break;
            case "Delete":
                command.Delete(command.Car.Id);
                bw.Write($"Car deleted: {command.Car.Id}");
                break;
            default:
                Console.WriteLine("Unknown command");
                break;
        }
    }
}
