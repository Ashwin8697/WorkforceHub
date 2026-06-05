using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkforceHub.Core.DTOs;
using WorkforceHub.Core.Interfaces;

namespace WorkforceHub.Web.Controllers
{
    [AllowAnonymous]
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;


    public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginRequestDto loginRequest)
        {
            var token = await _authService.LoginAsync(loginRequest);

            if (token == null)
            {
                ViewBag.Error = "Invalid Username or Password";
                return View();
            }

            ViewBag.Token = token;

            return View("LoginSuccess");
        }

        [HttpGet]
        public IActionResult Logout()
        {
            return RedirectToAction("Login");
        }
    }


}
