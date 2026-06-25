using ContosoPizza.Models;
using ContosoPizza.Data;
using Microsoft.EntityFrameworkCore;
using ContosoPizza.DTO;
using Microsoft.AspNetCore.Http.HttpResults;

namespace ContosoPizza.Services
{
    public class PizzaServices : IPizzaInterface
    {
        private readonly ContosoPizzaContext _context;

        public PizzaServices(ContosoPizzaContext context)
        {
            _context = context;
        }

        public async Task<ResponseModel<List<PizzaModel>>> CreateNewPizza(PizzaCreationDto pizzaCreationDto)
        {
            ResponseModel<List<PizzaModel>> response = new();
            try
            {

                var pizza = new PizzaModel()
                {
                    Name = pizzaCreationDto.Name,
                    Price = pizzaCreationDto.Price
                };


                _context.Add(pizza);
                await _context.SaveChangesAsync();

                response.Data = await _context.Pizzas.ToListAsync();
                response.MessageResponse = $"Pizza: {pizza.Name} adicionada com sucesso.";

                return response;


            }
            catch (Exception ex)
            {
                response.MessageResponse = ex.Message;
                response.Status = false;
                return response;

            }
        }

        public async Task<ResponseModel<List<PizzaModel>>> DeletePizza(int pizzaId)
        {
            ResponseModel<List<PizzaModel>> response = new();

            try
            {
                var pizza = await _context.Pizzas
                    .FirstOrDefaultAsync(p => p.Id == pizzaId);

                if (pizza is null)
                {
                    response.MessageResponse = "Pizza não localizada";
                    return response;
                }
                _context.Pizzas.Remove(pizza);
                await _context.SaveChangesAsync();
                response.MessageResponse = $"Pizza: {pizza.Name} removida com sucesso";
                return response;
            }
            catch (Exception ex)
            {
                
                response.MessageResponse = ex.Message;
                response.Status = false;
                return response;
            }
        }

        public async Task<ResponseModel<List<PizzaModel>>> EditPizza(PizzaEditDto pizzaEditDto)
        {
            ResponseModel<List<PizzaModel>> response = new();
            try
            {
                var pizza = await _context.Pizzas
                    .FirstOrDefaultAsync(pizza => pizza.Id == pizzaEditDto.Id);
                if (pizza is null)
                {
                    response.MessageResponse = "Nenhuma pizza localizada";
                    return response;
                }

                pizza.Name = pizzaEditDto.Name;
                pizza.Price = pizzaEditDto.Price;

                _context.Update(pizza);
                await _context.SaveChangesAsync();

                response.Data = await _context.Pizzas.ToListAsync();
                response.MessageResponse = "Pizza alterada com sucesso";

                return response;

            }
           catch (Exception ex)
            {                
                response.MessageResponse = ex.Message;
                response.Status = false;
                return response;
            }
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
                response.MessageResponse = $"Pizza: {pizza.Name} prontinha para você";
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