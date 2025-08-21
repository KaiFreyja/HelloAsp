using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyWebAPI.DB;
using MyWebAPI.Model;

namespace MyWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : BaseController
    {
        private readonly ExamReviewDBContext _context;
        public ProductController(ExamReviewDBContext context)
        {
            _context = context;
        }


        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts(string sortBy = "product_id",string sortOrder = "asc")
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

        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetProductOne(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            return product;
        }

        [HttpPost]
        public async Task<ActionResult> Insert([FromBody]Product product)
        {
            if (ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return Ok(new {message = "新增成功",id = product.product_id });
        }

        [HttpPut]
        public async Task<ActionResult> update([FromBody] Product product)
        {
            var exiting = await _context.Products.FindAsync(product.product_id);
            if (exiting == null)
            {
                return NotFound(new {message = "找不到產品" });
            }

            exiting.name = product.name;
            exiting.price = product.price;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "更新失敗" });
            }

            return Ok(new {message = "更新成功" });
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> delete(int id)
        {
            var exing = await _context.Products.FindAsync(id);
            if (exing == null)
            {
                return NotFound();
            }

            _context.Products.Remove(exing);
            _context.SaveChanges();

            return Ok(new {message = "刪除成功" });
        }
     }
}
