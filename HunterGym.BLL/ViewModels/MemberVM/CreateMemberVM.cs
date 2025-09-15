using HunterGym.DAL.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HunterGym.BLL.ViewModels.MemberVM
{
    public class CreateMemberVM
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Phone]
        public string? Phone { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        [Required]
        public DateTime JoinDate { get; set; } = DateTime.UtcNow;

        public DateTime? EndDate { get; set; }

        [Required]
        [Range(0, double.MaxValue)]
        public double Price { get; set; }

        public string? Notes { get; set; }

        [Required]
        public Member.SubscriptionTypeEnum SubscriptionType { get; set; }
    }

}
