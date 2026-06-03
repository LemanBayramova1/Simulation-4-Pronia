using System.ComponentModel.DataAnnotations;

namespace Simulation_4.Areas.Admin.ViewModels.Product
{
    public class CreateProductVm
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 50 characters")]
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        [Required(ErrorMessage = "Category is required")]
        public int CategoryId { get; set; }
        [Required(ErrorMessage = "ImageFile is required")]
        public IFormFile? ImageFile { get; set; }
    }
}
