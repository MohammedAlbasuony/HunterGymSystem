using HunterGym.DAL.Entities;
using System.ComponentModel.DataAnnotations;

namespace HunterGym.BLL.ViewModels.MemberVM
{
    public class UpdateMemberVM
    {
        [Required]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Phone]
        public string? Phone { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        public DateTime JoinDate { get; set; }

        public DateTime? EndDate { get; set; }

        public bool IsActive { get; set; }

        [Range(0, double.MaxValue)]
        public double Price { get; set; }

        public string? Notes { get; set; }

        [Required]
        public Member.SubscriptionTypeEnum SubscriptionType { get; set; }
    }

}
