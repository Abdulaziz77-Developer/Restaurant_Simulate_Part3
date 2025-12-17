using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant_Simulate_Part3.Models
{
    public  sealed class Drink : MenuItem
    {
        public Drink(string name) : base(name) { }

        public override void Obtain() => State = "Obtained";
        public override void Serve() => State = "Served";
    }
}
