using ContosoPizza.Models;
using ContosoPizza.Data;
using Microsoft.EntityFrameworkCore;

namespace ContosoPizza.Services
{
    public class PizzaServices
    {
        private readonly ContosoPizzaContext _context;

        public PizzaServices(ContosoPizzaContext context)
        {
            _context = context;
        }
        
    }
}