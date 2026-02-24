using Example.Shared.Models;
using Example.Shared.Services;

namespace Example.Client;

public class UserService : ClientBase<Users>, IUserService
{
    public UserService() : base() { }

    public Task<Guid> LoginAsync(Users model)
    {

        throw new NotImplementedException();
    }
}
