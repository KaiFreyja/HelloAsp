using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyASPMVC.DB;
using MyASPMVC.Models;

namespace MyASPMVC.Controllers
{
    public class CustomerController : BaseController
    {
        private readonly ExamReviewDBContext _context;
        public CustomerController(ExamReviewDBContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // 這裡可以呼叫資料庫或 Service 取得資料
            var customers = await GetCustomers();
            return View(customers.Value);
        }

        public async Task<ActionResult<IEnumerable<Customer>>> GetCustomers(string sortBy = "customer_id", string sortOrder = "asc")
        {
            IQueryable<Customer> query = _context.Customers;
            switch (sortBy.ToLower())
            {
                case "name":
                    query = sortOrder.ToLower() == "desc" ? query.OrderByDescending(c => c.name) : query.OrderBy(c => c.name);
                    break;

                case "email":
                    query = sortOrder.ToLower() == "desc" ? query.OrderByDescending(c => c.email) : query.OrderBy(c => c.email);
                    break;

                case "country":
                    query = sortOrder.ToLower() == "desc" ? query.OrderByDescending(c => c.country) : query.OrderBy(c => c.country);
                    break;

                default:
                    query = sortOrder.ToLower() == "desc" ? query.OrderByDescending(c => c.customer_id) : query.OrderBy(c => c.customer_id);
                    break;
            }

            var customers = await query.ToListAsync();
            return customers;
        }
    }
}
