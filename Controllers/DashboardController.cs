using ExpenseTracker.Data;
using ExpenseTracker.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ExpenseTracker.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var expenses = await _context.Expenses
                .Where(e => e.UserId == userId)
                .ToListAsync();

            var totalExpenses = expenses.Sum(e => e.Amount);
            
            var categoryBreakdown = expenses
                .GroupBy(e => e.Category)
                .ToDictionary(g => g.Key, g => g.Sum(e => e.Amount));

            var recentExpenses = expenses
                .OrderByDescending(e => e.Date)
                .Take(5)
                .ToList();

            var model = new DashboardViewModel
            {
                TotalExpenses = totalExpenses,
                CategoryBreakdown = categoryBreakdown,
                RecentExpenses = recentExpenses
            };

            return View(model);
        }
    }
}
