using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Dashboard.BLL
{
    public class ProductCreateDto
    {
       // [Required(ErrorMessage = "title is mandatory")]
       //[Remote(action: "IsUniqueTitle", controller:"Product",ErrorMessage ="this title is exist")]
        public string Title { get; set; }
        public string Description { get; set; }
        

        public int Count { get; set; }
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
    }
}
