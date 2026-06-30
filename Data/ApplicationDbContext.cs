using Microsoft.EntityFrameworkCore;
using Mahrukh_Arshad_IU05_0123_0529.Models;

namespace Mahrukh_Arshad_IU05_0123_0529.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<FoodItem> FoodItems { get; set; }
        public DbSet<Order> Orders { get; set; }
    }
}
