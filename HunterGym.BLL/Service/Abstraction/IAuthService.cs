using HunterGym.BLL.ViewModels.AuthVM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HunterGym.BLL.Service.Abstraction
{
    public interface IAuthService
    {
        
        Task<bool> RegisterOwnerAsync(RegisterVM model);
        Task<string> LoginAsync(LoginVM model);
        Task<bool> SignOutAsync();

        //Task<IdentityResult> RegisterUserAsync(RegisterVM model);
    }
}
