namespace EFCoreSerializationDemo.Models
{
    // Entity that will store JSON data in the database
    public class EmployeeRecord
    {
        public int Id { get; set; }
        public string JsonData { get; set; }
    }
}
