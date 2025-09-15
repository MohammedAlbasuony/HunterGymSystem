using HunterGym.BLL.ViewModels.Dashboard;
using HunterGym.DAL.DB;
using HunterGym.DAL.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

[Authorize(Roles = "Owner")]
public class HomeController : Controller
{
    private readonly ApplicationDBcontext _context;
    private readonly ILogger<HomeController> _logger;

    public HomeController(ApplicationDBcontext context, ILogger<HomeController> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        var now = DateTime.Now;
        var firstDayOfMonth = new DateTime(now.Year, now.Month, 1);
        var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);

        // Get members added this month
        var newMembersThisMonth = await _context.members
            .Where(m => m.JoinDate >= firstDayOfMonth && m.JoinDate <= lastDayOfMonth)
            .CountAsync();

        // Get members whose subscriptions end this month
        var membersEndingThisMonth = await _context.members
            .Where(m => m.EndDate.HasValue &&
                       m.EndDate.Value.Month == now.Month &&
                       m.EndDate.Value.Year == now.Year)
            .CountAsync();

        // Get members whose subscriptions end this week
        var startOfWeek = now.AddDays(-(int)now.DayOfWeek);
        var endOfWeek = startOfWeek.AddDays(6);
        var membersEndingThisWeek = await _context.members
            .Where(m => m.EndDate.HasValue &&
                       m.EndDate.Value >= startOfWeek &&
                       m.EndDate.Value <= endOfWeek)
            .CountAsync();

        // Calculate revenue for this month
        var revenueThisMonth = await _context.members
            .Where(m => m.IsActive &&
                       m.JoinDate <= lastDayOfMonth &&
                       (!m.EndDate.HasValue || m.EndDate.Value >= firstDayOfMonth))
            .SumAsync(m => m.Price);

        // ✅ FIXED: Get monthly new members data for chart
        var monthlyNewMembersRaw = await _context.members
            .Where(m => m.JoinDate >= now.AddMonths(-6)) // Last 6 months
            .GroupBy(m => new { m.JoinDate.Year, m.JoinDate.Month })
            .Select(g => new
            {
                g.Key.Year,
                g.Key.Month,
                Count = g.Count()
            })
            .OrderBy(x => x.Year).ThenBy(x => x.Month)
            .ToListAsync();

        // Transform safely in memory
        var monthlyNewMembers = monthlyNewMembersRaw
            .Select(x => new
            {
                Month = new DateTime(x.Year, x.Month, 1),
                x.Count
            })
            .ToList();

        // Get upcoming expiring subscriptions
        var upcomingExpiring = await _context.members
            .Where(m => m.EndDate.HasValue &&
                       m.EndDate.Value >= now &&
                       m.EndDate.Value <= now.AddDays(7))
            .OrderBy(m => m.EndDate)
            .Take(10)
            .ToListAsync();
        // Get members whose subscriptions ended in the past week
        var oneWeekAgo = now.AddDays(-7);
        var endedLastWeek = await _context.members
            .Where(m => m.EndDate.HasValue &&
                        m.EndDate.Value >= oneWeekAgo &&
                        m.EndDate.Value < now)
            .OrderByDescending(m => m.EndDate)
            .ToListAsync();


        var viewModel = new DashboardVM
        {
            NewMembersThisMonth = newMembersThisMonth,
            MembersEndingThisMonth = membersEndingThisMonth,
            MembersEndingThisWeek = membersEndingThisWeek,
            RevenueThisMonth = (decimal)revenueThisMonth,
            MonthlyNewMembers = monthlyNewMembers.ToDictionary(
                x => x.Month.ToString("MMM yyyy"),
                x => x.Count),
            UpcomingExpiringSubscriptions = upcomingExpiring,
            EndedLastWeekSubscriptions = endedLastWeek
        };


       



        return View(viewModel);


    }



}

