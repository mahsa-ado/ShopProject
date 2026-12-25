using System.ComponentModel.DataAnnotations;

namespace ShopProject.Application.Dtos.OrderDtos
{
    public class PostOrderDto
    {
        [Range(1, int.MaxValue)]
        public int CartId { get; set; }
    }
}
