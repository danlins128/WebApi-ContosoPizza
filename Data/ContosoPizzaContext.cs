using ContosoPizza.Models;
using Microsoft.EntityFrameworkCore;

namespace ContosoPizza.Data
{
    public class ContosoPizzaContext : DbContext
    {
        public DbSet<Customer> Customers {get; set;} = null!;
        public DbSet<Order> Orders {get; set;} = null!;
        public DbSet<OrderDetail> OrderDetails {get; set;} = null!;
        public DbSet<Pizza> Pizzas {get; set;} = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=ContosoPizza.db");
        }
    }
}