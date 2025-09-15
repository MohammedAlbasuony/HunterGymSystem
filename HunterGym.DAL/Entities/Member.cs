using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HunterGym.DAL.Entities
{
    public class Member
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public DateTime JoinDate { get; set; } = DateTime.UtcNow;
        public DateTime? EndDate { get; set; }
        public DateTime? AddedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
        public double Price { get; set; }
        public string? Notes { get; set; }
        public string? AddedBy { get; set; }
        public string? UpdatedBy { get; set; }
        public SubscriptionTypeEnum SubscriptionType { get; set; } 

        public enum SubscriptionTypeEnum 
        {
            Gym,
            Cardio,
            MultiGym,
            Box
        }
    }
}
