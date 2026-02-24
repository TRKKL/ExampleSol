using Example.API.Data;
using Example.API.Services;
using Example.Shared.Models;
using Example.Shared.Services;
using Microsoft.AspNetCore.Mvc;

namespace Example.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ServiceBase<Order>, IOrderService
{
    public OrdersController(AppDbContext appDbContext) : base(appDbContext)
    {
    }
}