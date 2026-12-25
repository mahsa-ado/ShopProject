using System.ComponentModel.DataAnnotations;

namespace ShopProject.Application.Dtos.ProductDtos
{
    public class PostProductDto
    {
        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [Range(typeof(decimal), "0", "9999999999999999.99")]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue)]
        public int Stock { get; set; }
        public string? CategoryName { get; set; }
        [Range(1, int.MaxValue)]
        public int CategoryId { get; set; }

    }
}
