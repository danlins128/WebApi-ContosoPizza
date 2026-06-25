using ContosoPizza.Models;
using Microsoft.EntityFrameworkCore;

namespace ContosoPizza.Data
{
    public class ContosoPizzaContext : DbContext
    {
        public ContosoPizzaContext (DbContextOptions<ContosoPizzaContext> options) : base (options) {}
        public DbSet<Customer> Customers {get; set;} = null!;
        public DbSet<Order> Orders {get; set;} = null!;
        public DbSet<OrderDetail> OrderDetails {get; set;} = null!;
        public DbSet<PizzaModel> Pizzas {get; set;} = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=ContosoPizza.db");
        }
    }
}