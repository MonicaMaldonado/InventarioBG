using Inventario.Models;

namespace Inventario.Repository
{
    public interface IUserRepository
    {
        Task<User> Authenticate(string username, string password);
    }
}
