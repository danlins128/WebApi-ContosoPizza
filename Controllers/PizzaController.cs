using Microsoft.AspNetCore.Mvc;
using ContosoPizza.Models;
using ContosoPizza.Services;
using ContosoPizza.DTO;

namespace ContosoPizza.Controllers;

[ApiController]
[Route("[controller]")]
public class PizzaController : ControllerBase
{
    private readonly IPizzaInterface _pizzaInterface;
    public PizzaController(IPizzaInterface pizzaServices)
    {
        _pizzaInterface = pizzaServices;
    }

    // Método GET para obter todas as pizzas
    [HttpGet("ListAllPizzas")]
    public async Task<ActionResult<ResponseModel<List<PizzaModel>>>> ListAllPizzas()
    {
        var pizzas = await _pizzaInterface.ListAllPizzas();
        return Ok (pizzas);
    }

    // Método GET para obter pizza pelo ID
    [HttpGet("FindPizzaForId/{pizzaId}")]
    public async Task<ActionResult<ResponseModel<PizzaModel>>> FindPizzaForId(int pizzaId)
    {
        var pizza = await _pizzaInterface.FindPizzaForId(pizzaId);
        return Ok (pizza);
    }

    // Método POST para adicionar uma nova pizza
    [HttpPost("CreatePizza")]
    public async Task<ActionResult<ResponseModel<List<PizzaModel>>>> CreateNewPizza(PizzaCreationDto pizzaCreationDto)
    {
        var pizza = await _pizzaInterface.CreateNewPizza(pizzaCreationDto);
        return Ok (pizza);
    }

    // Método PUT para atualizar uma pizza pelo id
    [HttpPut("EditPizza")]
    public async Task<ActionResult<ResponseModel<List<PizzaModel>>>> EditPizza(PizzaEditDto pizzaEditDto)
    {
        var pizza = await _pizzaInterface.EditPizza(pizzaEditDto);
        return Ok (pizza);
    }

    // Método DELETE para remover uma pizza pelo id
    [HttpDelete("DeletePizza/{pizzaId}")]
    public async Task<ActionResult<ResponseModel<List<PizzaModel>>>> DeletePizza(int pizzaId)
    {
        var pizza = await _pizzaInterface.DeletePizza(pizzaId);
        return Ok (pizza);
    }
}
