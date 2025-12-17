using Restaurant_Simulate_Part3.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant_Simulate_Part3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            TableRequest table = new TableRequest(3, 5);
            Server server = new Server();
            Cook cook = new Cook();

            server.Receive(table);
            server.Send(cook, table);
            server.Serve(table);
        }
    }
}
