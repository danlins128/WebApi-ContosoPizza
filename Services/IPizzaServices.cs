using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ContosoPizza.Models;

namespace ContosoPizza.Services
{
    public interface IPizzaServices
    {
        Task<ResponseModel<List<PizzaModel>>> ListAllPizzas();
        Task<ResponseModel<PizzaModel>> FindPizzaForId(int id);

    }
}