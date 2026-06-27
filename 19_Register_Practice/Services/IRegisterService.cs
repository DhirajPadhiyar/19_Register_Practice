using _19_Register_Practice.Models;

namespace _19_Register_Practice.Services
{
    public interface IRegisterService
    {
        Task<bool> RegisterAsync(RegisterView model);
    }
}
