using Simulation_4.Models.Base;

namespace Simulation_4.Models
{
    public class Product:BaseEntity
    {
        public string Name { get; set; }
        public  decimal Price { get; set; }
        public string Description { get; set; }
        public Category Category { get; set; }
        public int CategoryId { get; set; }
        public string ImageUrl { get; set; }
    }
}
