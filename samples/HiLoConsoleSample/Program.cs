namespace HiLoConsoleSample;

class Program
{
    static void Main(string[] args)
    {
        using var db = new SampleContext();
        db.Database.EnsureCreated();

        for (int i = 0; i < 25; i++)
        {
            db.Orders.Add(new Order { Name = $"Order {i}" });
        }

        db.SaveChanges();

        foreach (var order in db.Orders)
        {
            Console.WriteLine($"Order {order.Id} - {order.Name}");
        }
    }
}
