using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyWebAPI.DB;
using MyWebAPI.Model;

namespace MyWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : BaseController
    {
        private readonly ExamReviewDBContext _context;
        public CustomerController(ExamReviewDBContext context)
        {
            _context = context;
        }

        /*
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Customer>>> GetCustomers()
        {
            return await _context.Customers.ToListAsync();
        }*/

        
        [HttpGet]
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

        [HttpGet("{id}")]
        public async Task<ActionResult<Customer>> GetCustomerOne(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                return NotFound();
            }
            return customer;
        }

        [HttpPost]
        public async Task<ActionResult> Insert([FromBody]Customer customer)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();

            return Ok(new { meassage = "新增成功", id = customer.customer_id });
        }

        [HttpPut]
        public async Task<ActionResult> update([FromBody]Customer customer)
        {
            var exitingCustomer = await _context.Customers.FindAsync(customer.customer_id);
            if (exitingCustomer == null)
            {
                return NotFound(new {message = "找不到該客戶" });
            }

            exitingCustomer.name = customer.name;
            exitingCustomer.email = customer.email;
            exitingCustomer.country = customer.country;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "更新失敗" });
            }

            return Ok(new { message = "更新成功" });
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> delete(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                return NotFound(new {message = "找不到該客戶" });
            }
            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();

            return Ok(new {message = "刪除成功" });
        }
    }
}
