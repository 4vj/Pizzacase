using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pizzacase.Interfaces
{
    internal interface ICommunicationStrategy
    {
        void SendData(string data);
        string ReceiveData();
    }
}
