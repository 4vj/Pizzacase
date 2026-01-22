using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pizzacase.Interfaces
{
    public interface IPizza
    {
        decimal GetPrice();
        void Display();
    }
}
