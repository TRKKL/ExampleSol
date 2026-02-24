using Example.API.Data;
using Example.Shared.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Example.API.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class UserPaymentSummaryController : ControllerBase
    {
        private readonly AppDbContext _db;
        public UserPaymentSummaryController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<List<UserPaymentSummary>> GetAllAsync()
        {
            var query =
                from u in _db.Users
                join o in _db.Orders on u.UserId equals o.UserId into uo
                from o in uo.DefaultIfEmpty()
                join oi in _db.OrderedItems on o!.OrderId equals oi.OrderId into ooi
                from oi in ooi.DefaultIfEmpty()
                group oi by new { u.UserId, u.Name } into g
                select new UserPaymentSummary
                {
                    UserId = g.Key.UserId,
                    Name = g.Key.Name,
                    Total = g.Sum(x => (decimal?)((x != null ? x.Quantity : 0) * (x != null ? x.UnitPrice : 0m))) ?? 0m
                };

            return await query.OrderBy(x => x.UserId).ToListAsync();
        }
    }
}
