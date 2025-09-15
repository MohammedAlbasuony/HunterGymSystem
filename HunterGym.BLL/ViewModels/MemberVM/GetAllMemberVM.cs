using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HunterGym.BLL.ViewModels.MemberVM
{
    public class GetAllMemberVM
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public bool IsActive { get; set; }
        public double Price { get; set; }
        public string SubscriptionType { get; set; } = string.Empty;
        public DateTime JoinDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

}
