namespace FruitablesFrontToBack.Areas.Admin.ViewModels.ProductVMs
{
    public class GetAllProductVM
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; }

        public string Description { get; set; }

        public string CategoryName { get; set; }

        public IEnumerable<string> Tags { get; set; }

        }
}
