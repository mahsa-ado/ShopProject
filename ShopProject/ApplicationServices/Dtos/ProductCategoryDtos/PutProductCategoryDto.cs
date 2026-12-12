namespace ShopProject.ApplicationServices.Dtos.ProductCategories
{
    public class PutProductCategoryDto
    {
        public int Id { get; set; }
        public string CategoryName { get; set; } = string.Empty;
    }
}
