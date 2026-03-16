namespace WebApplication2.Models
{
    public class Products
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Cost { get; set; }
        public string Description { get; set; }
        public Products(int id, string name, double cost)
        {
            Id = id;
            Name = name;
            Cost = cost;
            Description = "";
        }
        public Products(int id, string name, double cost, string description = "")
        {
            Id = id;
            Name = name;
            Cost = cost;
            Description = description;
        }
    }
}
