namespace ContosoPizza.Models
{
    public class OrderDetail
    {
        public int Id {get; set;}
        public int Quantity {get; set;}
        public int PizzaId {get; set;}
        public int OrderId {get; set;}

        public Order Order {get; set; } = null!;
        public Pizza Pizza {get; set;} = null!;
    }
}