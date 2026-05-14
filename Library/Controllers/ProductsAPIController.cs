using Library.Models;
using System.Linq;
using System.Web.Http;

namespace Library.Controllers
{
    public class ProductsAPIController : ApiController
    {
        sign_up db = new sign_up();

        [HttpGet]
        public IHttpActionResult Get()
        {
            var products = db.Product.Select(p => new ProductDto
            {
                name = p.name,
                price = p.price,
                category = p.category,
                amount = p.amount
            }).ToList();

            return Json(products);
        }
    }

    public class ProductDto
    {
        public string name { get; set; }
        public decimal price { get; set; }
        public string category { get; set; }
        public int amount { get; set; }
    }
}