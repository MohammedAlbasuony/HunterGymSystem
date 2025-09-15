using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HunterGym.BLL.ViewModels.MemberVM
{
    public class GetMemberByIdVM
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public DateTime JoinDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsActive { get; set; }
        public double Price { get; set; }
        public string? Notes { get; set; }
        public string SubscriptionType { get; set; } = string.Empty;
        public string? AddedBy { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? AddedAt { get; set; } 
        public DateTime? UpdatedAt { get; set; } 
    }

}
