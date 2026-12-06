using System.ComponentModel.DataAnnotations;

namespace CarSales.Models.Forms
{
    public class CreateCarFormModel
    {
        public int? Id { get; set; }
        [Required, StringLength(50)]
        public required string Make { get; set; }
        [Required, StringLength(50)]
        public required string Model { get; set; }
       [Range(1886, 2100)]
        public required int Year { get; set; }
        [Range(0.0, 100000000.0)]
        public required decimal Price { get; set; }
         [Required, StringLength(30)]
        public required string Color { get; set; }
        [Required, StringLength(500)]
        public required string Description { get; set; }
        public IFormFile? Image { get; set; }
    }
}
