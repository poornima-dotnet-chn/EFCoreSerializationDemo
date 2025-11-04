using System;
using System.Linq;
using System.Text.Json;
using EFCoreSerializationDemo.Data;
using EFCoreSerializationDemo.Models;

namespace EFCoreSerializationDemo.Operations
{
    public class ReadEmployee
    {
        public static void Read()
        {
            using (var db = new AppDbContext())
            {
                var record = db.EmployeeData.OrderByDescending(e => e.Id).FirstOrDefault();


                if (record != null)
                {
                    Console.WriteLine("JSON from DB: " + record.JsonData);

                    // Deserialize JSON → Employee object
                    var emp = JsonSerializer.Deserialize<Employee>(record.JsonData);

                    Console.WriteLine($"\nDeserialized Employee:");
                    Console.WriteLine($"Id: {emp.Id}");
                    Console.WriteLine($"Name: {emp.Name}");
                    Console.WriteLine($"Department: {emp.Department}");
                    Console.WriteLine($"Salary: {emp.Salary}");
                }
                else
                {
                    Console.WriteLine("No records found!");
                }
            }
        }
    }
}
