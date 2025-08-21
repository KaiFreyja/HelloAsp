using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyWebAPI.DB;
using MyWebAPI.Model;

namespace MyWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : BaseController
    {
        private readonly ExamReviewDBContext _context;
        public OrderController(ExamReviewDBContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Order>>> GetOrders(string sortBy = "order_id", string sortOrder = "asc")
        {
            //return await _context.Orders.ToListAsync();

            IQueryable<Order> query = _context.Orders;
            switch (sortBy.ToLower())
            {
                case "customer_id":
                    query = sortOrder.ToLower() == "desc" ? query.OrderByDescending(c => c.customer_id) : query.OrderBy(c => c.customer_id);
                    break;

                case "order_date":
                    query = sortOrder.ToLower() == "desc" ? query.OrderByDescending(c => c.order_date) : query.OrderBy(c => c.order_date);
                    break;

                case "amount":
                    query = sortOrder.ToLower() == "desc" ? query.OrderByDescending(c => c.amount) : query.OrderBy(c => c.amount);
                    break;

                default:
                    query = sortBy.ToLower() == "desc" ? query.OrderByDescending(c => c.order_id) : query.OrderBy(c => c.order_id);
                    break;
            }

            var order = await query.ToListAsync();
            return order;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Order>> GetOrderOne(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }
            return order;
        }

        [HttpPost]
        public async Task<ActionResult> Insert([FromBody]Order order)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            return Ok(new { message = "新增成功", id = order.order_id });
        }

        [HttpPut]
        public async Task<ActionResult> update([FromBody] Order order)
        {
            var exiting = await _context.Orders.FindAsync(order.order_id);
            if (exiting == null)
            {
                return NotFound();
            }

            exiting.customer_id = order.customer_id;
            exiting.order_date = order.order_date;
            exiting.amount = order.amount;

            await _context.SaveChangesAsync();

            return Ok(new { message = "更新成功" });
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> delete(int id)
        {
            var exiting = await _context.Orders.FindAsync(id);
            if (exiting == null)
            {
                return NotFound();
            }

            _context.Orders.Remove(exiting);
            await _context.SaveChangesAsync();

            return Ok(new {message = "刪除成功" });
        }
    }
}
