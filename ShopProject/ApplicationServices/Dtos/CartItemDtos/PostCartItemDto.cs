namespace ShopProject.ApplicationServices.Dtos.CartItems
{
    public class PostCartItemDto
    {
        public int CartId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
