public class Command
{
    public string Action { get; set; } = "";
    public Car Car { get; set; } = new Car();

    public void Get()
    {
        using var db = new AppDbContext();
        var cars = db.Cars.ToList();
        Console.WriteLine("Cars in DB:");
        foreach (var car in cars)
            Console.WriteLine($"{car.Id} - {car.Model} - {car.Color} - {car.Year}");
        
    }

    public void Post()
    {
        using var db = new AppDbContext();
        db.Cars.Add(Car);
        db.SaveChanges();
        Console.WriteLine($"Car added: {Car.Model}");
    }

    public int Put(int id)
    {
        using var db = new AppDbContext();
        var existing = db.Cars.FirstOrDefault(c => c.Id == id);
        if (existing != null)
        {
            existing.Model = Car.Model;
            existing.Color = Car.Color;
            existing.Year = Car.Year;
            db.SaveChanges();
            Console.WriteLine($"Car updated: {Car.Model}");

        }
        return 0;
    }

    public int Delete(int id)
    {
        using var db = new AppDbContext();
        var existing = db.Cars.FirstOrDefault(c => c.Id == id);
        if (existing != null)
        {
            db.Cars.Remove(existing);
            db.SaveChanges();
            Console.WriteLine($"Car deleted: {id}");
        }
        return 0;
    }
}
