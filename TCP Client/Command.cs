public class Command
{
    public string Action { get; set; } = "";
    public Car Car { get; set; } = new Car();

    public void Get()
    {
        Console.WriteLine("Get Command");
    }

    public void Post()
    {
        Console.WriteLine("Post Command");
    }

    public int Put(int id)
    {
        Console.WriteLine("Put Command");
        return 0;
    }

    public int Delete(int id)
    {
        Console.WriteLine("Delete Command");
        return 0;
    }
}
