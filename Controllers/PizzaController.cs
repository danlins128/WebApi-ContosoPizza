using Microsoft.AspNetCore.Mvc;
using ContosoPizza.Models;
using ContosoPizza.Services;

namespace ContosoPizza.Controllers;

[ApiController]
[Route("[controller]")]
public class PizzaController : ControllerBase
{
    private readonly IPizzaServices _pizzaInterface;
    public PizzaController(IPizzaServices pizzaServices)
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

    // // Método POST para adicionar uma nova pizza
    // [HttpPost]
    // public IActionResult Create(Pizza pizza)
    // {
    //     PizzaServices.Add(pizza);
    //     return CreatedAtAction(nameof(Get), new {id = pizza.Id}, pizza);
    // }

    // // Método PUT para atualizar uma pizza pelo id
    // [HttpPut("{id}")]
    // public IActionResult Update(int id, Pizza pizza)
    // {
    //     if (id != pizza.Id) return BadRequest();
        
    //     var existingPizza = PizzaServices.Get(id);
    //     if (existingPizza is null) return NotFound();

    //     PizzaServices.Update(pizza);
    //     return NoContent();
    // }

    // // Método DELETE para remover uma pizza pelo id
    // [HttpDelete("{id}")]
    // public IActionResult Delete(int id)
    // {
    //     var pizza = PizzaServices.Get(id);
    //     if (pizza is null) return NotFound();
        
    //     PizzaServices.Delete(id);
    //     return NoContent();
    // }
}
