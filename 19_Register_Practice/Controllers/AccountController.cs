using _19_Register_Practice.Models;
using _19_Register_Practice.Services;
using Microsoft.AspNetCore.Mvc;

namespace _19_Register_Practice.Controllers
{
    public class AccountController : Controller
    {
        private readonly IRegisterService _registerService;
        public AccountController(IRegisterService registerService)
        {
            _registerService = registerService;
        }
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(RegisterView model)
        {
            if (!ModelState.IsValid)
                return View(model);

            bool result = await _registerService.RegisterAsync(model);

            if (result)
                return RedirectToAction("Index", "Home");

            ModelState.AddModelError("", "Registration failed.");
            return View(model);
        }
    }
}
