using HunterGym.DAL.Entities;

namespace HunterGym.BLL.ViewModels.Dashboard
{
    public class DashboardVM
    {
        public int NewMembersThisMonth { get; set; }
        public int MembersEndingThisMonth { get; set; }
        public int MembersEndingThisWeek { get; set; }
        public decimal RevenueThisMonth { get; set; }
        public Dictionary<string, int> MonthlyNewMembers { get; set; } = new();
        public List<Member> UpcomingExpiringSubscriptions { get; set; } = new();
        public List<Member> EndedLastWeekSubscriptions { get; set; }

    }
}
