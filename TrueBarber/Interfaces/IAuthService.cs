using TrueBarber.Models;

namespace TrueBarber.Interfaces
{
    public interface IAuthService
    {
        Task<User> Registration();

    }
}
