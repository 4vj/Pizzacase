using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pizzacase.Interfaces;

namespace Pizzacase.Classes
{
    public class PizzaOrderVisitor : IPizzaVisitor
    {
        public void Visit(SimplePizza pizza)
        {
            Console.WriteLine("Processing order for simple pizza: " + pizza.GetPrice());
        }

        public void Visit(PizzaWithToppings pizza)
        {
            Console.WriteLine("Processing order for pizza with toppings: " + pizza.GetPrice());
        }
    }
}
