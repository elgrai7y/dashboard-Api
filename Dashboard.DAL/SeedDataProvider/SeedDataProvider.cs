using Dashboard.DAl;

namespace Dashboard.DAL
{
    public class SeedDataProvider
    {

        // Seeding
        public static List<Category> GetCategories()
        {
            var createdDate = new DateTime(2026, 3, 1, 10, 30, 0);

            return new List<Category>()
            {
                new Category { Name = "category 1" ,CreatedAt=createdDate},
                new Category { Name = "category 2",CreatedAt=createdDate },
                new Category { Name = "category 3" ,CreatedAt=createdDate},
            };
        }
        public static List<Product> GetProducts()
        {
            var createdDate = new DateTime(2026, 3, 1, 10, 30, 0);

            return new List<Product>
        {
            new  Product{  Title = "Laptop", Description = "High-performance gaming laptop", Price = 1299.99m, Count = 15,CategoryId=1 ,CreatedAt=createdDate},
            new Product{ Title = "Wireless Mouse", Description = "Ergonomic wireless mouse with USB receiver", Price = 29.99m, Count = 50,CategoryId=3 ,CreatedAt=createdDate},
            new Product{ Title = "Mechanical Keyboard", Description = "RGB backlit mechanical keyboard", Price = 89.99m, Count = 30 ,CategoryId=2,CreatedAt=createdDate},
            new Product{  Title = "USB-C Hub", Description = "7-in-1 USB-C hub with HDMI and SD card reader", Price = 45.50m, Count = 25,CategoryId=1,CreatedAt=createdDate },
            new Product{ Title = "Noise Cancelling Headphones", Description = "Over-ear wireless headphones with active noise cancellation", Price = 199.99m, Count = 12,CategoryId=3 ,CreatedAt=createdDate},
            new Product{  Title = "Webcam 1080p", Description = "Full HD webcam with built-in microphone", Price = 69.99m, Count = 20,CategoryId=1,CreatedAt=createdDate },
            new Product{  Title = "Portable SSD 1TB", Description = "External solid-state drive with USB 3.2", Price = 149.99m, Count = 18,CategoryId=2 ,CreatedAt=createdDate}
        };
        }
    }
}
