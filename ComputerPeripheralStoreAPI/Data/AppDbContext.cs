using Microsoft.EntityFrameworkCore;
using ComputerPeripheralStoreAPI.Models;

namespace ComputerPeripheralStoreAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Peripheral> Peripherals { get; set; }
    }
}
