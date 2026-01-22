using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pizzacase.Interfaces;

namespace Pizzacase.Classes
{
    public class SimplePizza : IPizza
    {
        public decimal GetPrice()
        {
            return 5.0m; // Price of a Margherita pizza
        }

        public void Display()
        {
            Console.WriteLine("Margherita");
        }
    }
}
