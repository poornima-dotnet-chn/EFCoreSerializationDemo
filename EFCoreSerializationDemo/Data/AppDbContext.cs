using Microsoft.EntityFrameworkCore;
using EFCoreSerializationDemo.Models;

namespace EFCoreSerializationDemo.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<EmployeeRecord> EmployeeData { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=ENCAPJCHNLT0468\\MSSQLSERVER02;Database=SerializationDemo;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}
