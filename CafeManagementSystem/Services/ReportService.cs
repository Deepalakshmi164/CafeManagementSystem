using CafeManagementSystem.Data;
using CafeManagementSystem.DTOs;
using Microsoft.EntityFrameworkCore;

namespace CafeManagementSystem.Services
{
    public class ReportService
    {
        private readonly AppDbContext _context;

        public ReportService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ReportDTO> GetReportAsync()
        {
            var today = DateTime.UtcNow.Date;
            var completedOrders = await _context.Orders
                .Where(o => o.IsCompleted && o.CreatedAt.Date == today)
                .ToListAsync();

            var totalRevenue = completedOrders.Sum(o =>
            {
                var drink = _context.Drinks.FirstOrDefault(d => d.DrinkId == o.DrinkId);
                return drink != null ? drink.Price * o.Quantity : 0;
            });

            var bestSelling = completedOrders
                .GroupBy(o => o.DrinkId)
                .OrderByDescending(g => g.Sum(o => o.Quantity))
                .Select(g => _context.Drinks.FirstOrDefault(d => d.DrinkId == g.Key)?.Name)
                .FirstOrDefault();

            return new ReportDTO
            {
                TotalOrders = completedOrders.Count,
                TotalRevenue = totalRevenue,
                BestSellingDrink = bestSelling ?? "None"
            };
        }
    }
}
