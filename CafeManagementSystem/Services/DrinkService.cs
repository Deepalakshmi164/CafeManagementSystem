using CafeManagementSystem.Data;
using CafeManagementSystem.DTOs;
using CafeManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace CafeManagementSystem.Services
{
    public class DrinkService
    {

        private readonly AppDbContext _context;

        public DrinkService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Drink>> GetAllDrinksAsync() => await _context.Drinks.ToListAsync();

        public async Task AddDrinkAsync(DrinkDTO dto)
        {
            var drink = new Drink { Name = dto.Name, Price = dto.Price };
            _context.Drinks.Add(drink);
            await _context.SaveChangesAsync();
        }

        public async Task ToggleAvailabilityAsync(int id)
        {
            var drink = await _context.Drinks.FindAsync(id);
            if (drink != null)
            {
                drink.IsAvailable = !drink.IsAvailable;
                await _context.SaveChangesAsync();
            }
        }
    }
}
