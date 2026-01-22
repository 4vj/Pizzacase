using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pizzacase.Interfaces;

namespace Pizzacase.Interfaces
{
    public class PizzaWithToppings : IPizza
    {
        private readonly IPizza basePizza;
        private readonly List<string> toppings;

        public PizzaWithToppings(IPizza basePizza)
        {
            this.basePizza = basePizza;
            toppings = new List<string>();
        }

        public decimal GetPrice()
        {
            decimal totalPrice = basePizza.GetPrice(); // Base price of the pizza

            // Add price for each topping (assuming each topping costs 1.0)
            totalPrice += toppings.Count;

            return totalPrice;
        }

        public void Display()
        {
            basePizza.Display();
            Console.Write(" with ");
            foreach (var topping in toppings)
            {
                Console.Write(topping + ", ");
            }
            Console.WriteLine("extra toppings");
        }
    }
}
