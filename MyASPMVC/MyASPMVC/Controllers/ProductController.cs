using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyASPMVC.DB;
using MyASPMVC.Models;

namespace MyASPMVC.Controllers
{
    public class ProductController : BaseController
    {
        private readonly ExamReviewDBContext _context;
        public ProductController(ExamReviewDBContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // 這裡可以呼叫資料庫或 Service 取得資料
            var products = await GetProducts();
            return View(products.Value);
        }

        public async Task<ActionResult<IEnumerable<Product>>> GetProducts(string sortBy = "product_id", string sortOrder = "asc")
        {
            //return await _context.Products.ToListAsync();

            IQueryable<Product> query = _context.Products;
            switch (sortOrder.ToLower())
            {
                case "name":
                    query = sortOrder.ToLower() == "desc" ? query.OrderByDescending(c => c.name) : query.OrderBy(c => c.name);
                    break;

                case "price":
                    query = sortOrder.ToLower() == "desc" ? query.OrderByDescending(c => c.price) : query.OrderBy(c => c.price);
                    break;

                default:
                    query = sortOrder.ToLower() == "desc" ? query.OrderByDescending(c => c.product_id) : query.OrderBy(c => c.product_id);
                    break;
            }

            var productes = await query.ToListAsync();
            return productes;
        }
    }
}
