using Example.API.Data;
using Example.API.Services;
using Example.Shared.Models;
using Example.Shared.Services;
using Microsoft.AspNetCore.Mvc;

namespace Example.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ServiceBase<Users>, IUserService
{
    public UsersController(AppDbContext appDbContext) : base(appDbContext)
    {

    }

    [HttpPost(nameof(LoginAsync))]
    public Task<Guid> LoginAsync(Users model)
    {
        throw new NotImplementedException();
    }
}
