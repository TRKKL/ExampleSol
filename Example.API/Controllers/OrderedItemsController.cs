using Example.API.Data;
using Example.API.Services;
using Example.Shared.Models;
using Example.Shared.Services;
using Microsoft.AspNetCore.Mvc;

namespace Example.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrderedItemsController : ServiceBase<OrderedItem>, IOrderedItemService
{
    public OrderedItemsController(AppDbContext appDbContext) : base(appDbContext)
    {
    }
    
}