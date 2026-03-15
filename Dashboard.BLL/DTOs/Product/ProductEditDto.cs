using Microsoft.AspNetCore.Mvc.Rendering;

namespace Dashboard.BLL

{
    public class ProductEditDto
    {
        public int Id { get; set; }

        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int Count { get; set; }
       

    }
}
