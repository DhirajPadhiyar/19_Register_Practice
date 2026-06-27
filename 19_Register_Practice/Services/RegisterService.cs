using _19_Register_Practice.Models;
using _19_Register_Practice.Services;
using Microsoft.AspNetCore.Identity;

public class RegisterService : IRegisterService
{
    private readonly UserManager<ApplicationUser> _userManager;

    public RegisterService(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<bool> RegisterAsync(RegisterView model)
    {
        var user = new ApplicationUser
        {
            UserName = model.UserName,
            Email = model.Email
        };

       

        var result = await _userManager.CreateAsync(user, model.Password);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                Console.WriteLine(error.Description);
            }
        }
        return result.Succeeded;
    }
}