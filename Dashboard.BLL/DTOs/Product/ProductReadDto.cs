namespace Dashboard.BLL
{
    public class ProductReadDto
    {
        public int Id { get; set; }

        public string Title { get; set; }
        public string Description { get; set; }


        public string Image { get; set; }
        public decimal Price { get; set; }
        public int Count { get; set; }
        public string CategoryName { get; set; }


    }
}
