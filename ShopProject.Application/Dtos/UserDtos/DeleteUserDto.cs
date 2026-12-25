using System.ComponentModel.DataAnnotations;

namespace ShopProject.Application.Dtos.UserDtos
{
    public class DeleteUserDto
    {
        [Range(1, int.MaxValue)]
        public int Id { get; set; }
    }
}
