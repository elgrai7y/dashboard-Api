
namespace Dashboard.DAL
{
    public class Product
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string? ImageURL { get; set; }

        public decimal Price { get; set; }
        public int Count { get; set; }
        public DateOnly? ExpireDate { get; set; }


        public int CategoryId { get; set; }
        public Category Category { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; } 



    }
}
