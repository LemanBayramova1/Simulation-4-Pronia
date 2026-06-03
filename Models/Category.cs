using Simulation_4.Models.Base;

namespace Simulation_4.Models
{
    public class Category:BaseEntity
    {
        public string Name { get; set; }
        public List<Product> Products { get; set; }
    }
}
