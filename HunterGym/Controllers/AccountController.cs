using HunterGym.BLL.Service.Abstraction;
using HunterGym.BLL.Service.Implementation;
using HunterGym.BLL.ViewModels.AuthVM;
using HunterGym.DAL.DB;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HunterGym.PLL.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthService _authService;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public AccountController(SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager , IAuthService authService)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _authService = authService;
        }
        

      

        [HttpGet]
        public IActionResult Register()
        {           
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Register(RegisterVM model)
        {
            if (ModelState.IsValid)
            {
                var result = await _authService.RegisterOwnerAsync(model);
                if (result)
                {
                    // Optionally send confirmation email
                    return RedirectToAction("Index", "Home");
                }
                ModelState.AddModelError("", "Registration failed");
            }
            return View(model);
        }



        // Login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginVM model)
        {
            if (ModelState.IsValid)
            {
                // Try to sign in
                var result = await _signInManager.PasswordSignInAsync(
                    model.Email,
                    model.Password,
                    isPersistent: false, // set true if you want "Remember Me"
                    lockoutOnFailure: false);

                if (result.Succeeded)
                {
                    return RedirectToAction("GetAllMembers", "Member");
                }

                if (result.IsLockedOut)
                {
                    ModelState.AddModelError("", "Account is locked.");
                }
                else
                {
                    ModelState.AddModelError("", "Invalid login attempt.");
                }
            }

            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login", "Account");
        }

    }
}
