using System.Collections.Generic;
using ExpenseTracker.Models;

namespace ExpenseTracker.ViewModels
{
    public class DashboardViewModel
    {
        public decimal TotalExpenses { get; set; }
        public Dictionary<string, decimal> CategoryBreakdown { get; set; }
        public List<Expense> RecentExpenses { get; set; }
    }
}
