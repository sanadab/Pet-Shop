using Library.Models;
using System.Linq;
using System.Web.Http;

namespace Library.Controllers
{
    public class StoreStatsAPIController : ApiController
    {
        sign_up db = new sign_up();

        [HttpGet]
        public IHttpActionResult Get()
        {
            var stats = new StoreStatsDto
            {
                totalProducts = db.Product.Count(),
                totalStock = db.Product.Sum(p => p.amount),
                lowStockProducts = db.Product.Count(p => p.amount <= 5),
                averagePrice = db.Product.Average(p => p.price)
            };

            return Json(stats);
        }
    }

    public class StoreStatsDto
    {
        public int totalProducts { get; set; }
        public int totalStock { get; set; }
        public int lowStockProducts { get; set; }
        public decimal averagePrice { get; set; }
    }
}