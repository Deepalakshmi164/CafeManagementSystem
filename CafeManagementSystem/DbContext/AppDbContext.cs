using CafeManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace CafeManagementSystem.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Drink> Drinks { get; set; }
        public DbSet<Order> Orders { get; set; }

                
        
         
        
    }
}
