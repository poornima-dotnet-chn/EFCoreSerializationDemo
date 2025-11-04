using EFCoreSerializationDemo.Operations;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== EF Core Serialization Demo ===\n");

        // Save JSON data to DB
        SaveEmployee.Save();

        Console.WriteLine("\n--- Retrieving Data ---\n");

        // Read JSON data from DB
        ReadEmployee.Read();

        Console.WriteLine("\n=== End of Demo ===");
    }
}
