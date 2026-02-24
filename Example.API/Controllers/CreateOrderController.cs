using Example.API.Data;
using Example.Shared.Models;
using Example.Shared.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Example.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CreateOrderController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IProductService _productService; 

        public CreateOrderController(AppDbContext db, IProductService productService)
        {
            _db = db;
            _productService = productService;
        }

        [HttpPost("/api/CreateOrder/AddAsync")]
        public async Task<ActionResult<CreateOrder>> AddAsync([FromBody] CreateOrder req)
        {
            

            var name = (req.Name ?? string.Empty);
            var productName = (req.ProductName ?? string.Empty);



            
            var user = await _db.Users.FirstOrDefaultAsync(x => x.Name == name);
            if (user == null)
            {
                user = new Users { Name = name };
                _db.Users.Add(user);
                await _db.SaveChangesAsync();
            }

            
            var product = await _productService.GetByNameAsync(productName);

            
            var order = new Order
            {
                UserId = user.UserId,
                OrderDate = DateTime.UtcNow
            };
            _db.Orders.Add(order);
            await _db.SaveChangesAsync();

           
            var item = new OrderedItem
            {
                OrderId = order.OrderId,
                ProductCode = product.ProductCode,
                Quantity = req.Quantity,
                UnitPrice = product.Price
            };
            _db.OrderedItems.Add(item);
            await _db.SaveChangesAsync();

            return Ok(req);
        }

        [HttpPost("Add")]
        public Task<ActionResult<CreateOrder>> Add([FromBody] CreateOrder req) => AddAsync(req);
    }
}
