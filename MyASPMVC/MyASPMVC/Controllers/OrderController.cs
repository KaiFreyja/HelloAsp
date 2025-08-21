using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyASPMVC.DB;
using MyASPMVC.Models;

namespace MyASPMVC.Controllers
{
    public class OrderController : BaseController
    {
        private readonly ExamReviewDBContext _context;
        public OrderController(ExamReviewDBContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // 這裡可以呼叫資料庫或 Service 取得資料
            var orders = await GetOrders();
            return View(orders.Value);
        }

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
    }
}
