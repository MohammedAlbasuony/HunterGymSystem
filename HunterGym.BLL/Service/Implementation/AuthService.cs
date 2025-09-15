using HunterGym.BLL.Service.Abstraction;
using HunterGym.BLL.ViewModels.AuthVM;
using HunterGym.DAL.DB;
using HunterGym.DAL.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace HunterGym.BLL.Service.Implementation
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ILogger _Ilogger;

        public string Imagepath { get; private set; }

        public AuthService(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,     
            ILogger<AuthService> Ilooger
            )
        {
            _userManager = userManager;
            _signInManager = signInManager;          
            _Ilogger = Ilooger;
        }

        public async Task<bool> RegisterOwnerAsync(RegisterVM model)
        {
            var user = new ApplicationUser
            {
                UserName = model.UserName,
                Email = model.Email,
                Phone = model.Phone,
                PhoneNumber = model.Phone,              
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                var Owner = new Owner
                {
                    ApplicationUserId = user?.Id,
                };

                await _userManager.AddToRoleAsync(user, "Owner");

                return true;
            }

            return false;
        }

       
       
        // Login a user
        public async Task<string> LoginAsync(LoginVM model)
        {
            var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);

            if (result.Succeeded)
            {
                return "Login successful";
            }
            return "Invalid login attempt";
        }

        public async Task<bool> SignOutAsync()
        {
            try
            {
                await _signInManager.SignOutAsync();
                return true;
            }
            catch (Exception ex)
            {
                _Ilogger.LogError(ex, "An error occured while signing out .");
                return false;
            }
        }

        
    }
}
