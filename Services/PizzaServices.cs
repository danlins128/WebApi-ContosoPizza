using ContosoPizza.Models;
using ContosoPizza.Data;
using Microsoft.EntityFrameworkCore;

namespace ContosoPizza.Services
{
    public class PizzaServices : IPizzaServices
    {
        private readonly ContosoPizzaContext _context;

        public PizzaServices(ContosoPizzaContext context)
        {
            _context = context;
        }

        public async Task<ResponseModel<PizzaModel>> FindPizzaForId(int pizzaId)
        {
            ResponseModel<PizzaModel> response = new();
            try
            {
                var pizza = await _context.Pizzas.FirstOrDefaultAsync(p => p.Id == pizzaId);
                
                if (pizza == null)
                {
                    response.MessageResponse = "Nenhuma pizza localizada";
                    return response;
                }

                response.Data = pizza;
                response.MessageResponse = $"Pizza {pizza.Name} prontinha para você";
                return response;
            }
            catch (Exception ex)
            {
                response.MessageResponse = ex.Message;
                response.Status = false;
                return response;                
            }
        }

        public async Task<ResponseModel<List<PizzaModel>>> ListAllPizzas()
        {
            ResponseModel<List<PizzaModel>> response = new();
            try
            {                
                var pizzas = await _context.Pizzas.ToListAsync();
                response.Data = pizzas;
                response.MessageResponse = "Todas as pizzas estão sendo mostradas";
                return response;
            }
            catch (Exception ex)
            {
                response.MessageResponse = ex.Message;
                response.Status = false;
                return response;
            }
        }
    }
}