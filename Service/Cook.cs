using Restaurant_Simulate_Part3.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant_Simulate_Part3.Service
{
    public class Cook
    {

        public void Process(TableRequest table)
        {
            var chickens = table[new Chicken()];
            foreach (var item in chickens)
            {
                if (item is Chicken c)
                {
                    c.Obtain();
                    c.CutUp();
                    c.Cook();
                }
            }

            var eggs = table[new Egg(0)];
            foreach (var item in eggs)
            {
                if (item is Egg e)
                {
                    e.Obtain();
                    e.Crack();
                    e.Cook();
                    e.Dispose();
                }
            }
        }
    }
}
