using System.ComponentModel.DataAnnotations;

namespace ShopProject.Application.Dtos.UserDtos
{
    public class PutUserDto
    {
        public string Name { get; set; } = string.Empty;
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

    }
}
