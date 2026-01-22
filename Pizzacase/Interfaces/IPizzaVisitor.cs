using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pizzacase.Classes;

namespace Pizzacase.Interfaces
{
    public interface IPizzaVisitor
    {
        void Visit(SimplePizza pizza);
        void Visit(PizzaWithToppings pizza);
    }
}
