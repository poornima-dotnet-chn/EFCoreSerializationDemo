using System;
using System.Text.Json;
using EFCoreSerializationDemo.Data;
using EFCoreSerializationDemo.Models;

namespace EFCoreSerializationDemo.Operations
{
    public class SaveEmployee
    {
        public static void Save()
        {
            using (var db = new AppDbContext())
            {
                db.Database.EnsureCreated();

                var emp = new Employee
                {
                    Id = 3,
                    Name = "Deepa",
                    Department = "Finance",
                    Salary = 60000
                };

                // Serialize object to JSON
                string json = JsonSerializer.Serialize(emp);
                Console.WriteLine("Serialized JSON: " + json);

                // Save to DB
                db.EmployeeData.Add(new EmployeeRecord { JsonData = json });
                db.SaveChanges();

                Console.WriteLine("✅ Data saved successfully!");
            }
        }
    }
}
