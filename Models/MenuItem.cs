
using Restaurant_Simulate_Part3.Interfaces;

namespace Restaurant_Simulate_Part3.Models
{
    public abstract class MenuItem : IMenuItem
    {
        public string Name { get; protected set; }
        public string State { get; protected set; }

        public MenuItem(string name)
        {
            Name = name;
            State = "Requested";
        }

        public abstract void Obtain();
        public abstract void Serve();
    }
}
