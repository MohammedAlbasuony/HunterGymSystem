using HunterGym.DAL.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace HunterGym.DAL.DB
{
    public class ApplicationUser : IdentityUser
    {

        public string? Phone { get; set; }
        public bool IsDeleted { get; set; } = false;
       
        public virtual Owner Owner { get; set; }
      
    }
}
