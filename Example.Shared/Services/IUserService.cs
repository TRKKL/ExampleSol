using Example.Shared.Models;

namespace Example.Shared.Services;

public interface IUserService : IServiceBase<Users> 
{ 

    public Task<Guid> LoginAsync(Users model);
}
