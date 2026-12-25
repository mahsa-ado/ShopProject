using System.ComponentModel.DataAnnotations;

namespace ShopProject.Application.Dtos.OrderDtos
{
    public class DeleteOrderDto
    {
        [Range(1, int.MaxValue)]
        public int Id { get; set; }

    }
}
