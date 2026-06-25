using ContosoPizza.DTO;
using ContosoPizza.Models;

namespace ContosoPizza.Services
{
    public interface IPizzaInterface
    {
        Task<ResponseModel<List<PizzaModel>>> ListAllPizzas();
        Task<ResponseModel<PizzaModel>> FindPizzaForId(int id);
        Task<ResponseModel<List<PizzaModel>>> CreateNewPizza(PizzaCreationDto pizzaCreationDto);
        Task<ResponseModel<List<PizzaModel>>> EditPizza(PizzaEditDto pizzaEditDto);
        Task<ResponseModel<List<PizzaModel>>> DeletePizza(int pizzaId);
    }
}