using CafeManagementSystem.Data;
using CafeManagementSystem.DTOs;
using CafeManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace CafeManagementSystem.Services
{
    public class OrderService
    {
        private readonly AppDbContext _context;

        public OrderService(AppDbContext context)
        {
            _context = context;
        }
        public async Task CreateOrderAsync(OrderDTO dto)
        {
            var drink = await _context.Drinks.FindAsync(dto.DrinkId);
            if (drink == null || !drink.IsAvailable) throw new Exception("Invalid drink");

            var order = new Order
            {
                DrinkId = dto.DrinkId,
                CustomerName = dto.CustomerName,
                Quantity = dto.Quantity,
                CreatedAt = DateTime.UtcNow
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
        }

        public async Task CompleteOrderAsync(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order != null && !order.IsCompleted)
            {
                order.IsCompleted = true;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Order>> GetActiveOrdersAsync()
        {
            return await _context.Orders.Where(o => !o.IsCompleted).ToListAsync();
        }

        public async Task CancelOrderAsync(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order != null && !order.IsCompleted)
            {
                _context.Orders.Remove(order);
                await _context.SaveChangesAsync();
            }
        }

    }
}
