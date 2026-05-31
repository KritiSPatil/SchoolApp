using SchoolAPI.Models;

namespace SchoolAPI.DAL
{
    public interface IAuthRepository
    {
        Task<User?> GetUserByEmailAsync(string email);
        Task RegisterAsync(User user);
    }
}