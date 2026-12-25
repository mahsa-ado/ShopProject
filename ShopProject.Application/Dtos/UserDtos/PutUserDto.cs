using System.ComponentModel.DataAnnotations;

namespace ShopProject.Application.Dtos.UserDtos
{
    public class PutUserDto
    {
        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(254)]
        public string Email { get; set; } = string.Empty;

    }
}
