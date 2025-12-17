using Restaurant_Simulate_Part3.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant_Simulate_Part3.Service
{
    public  class TableRequest
    {
        private IMenuItem[,] requests;

        public TableRequest(int customers, int itemsPerCustomer)
        {
            requests = new IMenuItem[customers, itemsPerCustomer];
        }

        public void Add(int customer, IMenuItem item)
        {
            for (int i = 0; i < requests.GetLength(1); i++)
            {
                if (requests[customer, i] == null)
                {
                    requests[customer, i] = item;
                    return;
                }
            }
        }

        // Получение всех заказов клиента
        public IMenuItem[] this[int customer]
        {
            get
            {
                int len = requests.GetLength(1);
                IMenuItem[] result = new IMenuItem[len];
                for (int i = 0; i < len; i++)
                    result[i] = requests[customer, i];
                return result;
            }
        }

        // Получение всех заказов по типу
        public IMenuItem[] this[IMenuItem type]
        {
            get
            {
                int total = requests.Length;
                IMenuItem[] found = new IMenuItem[total];
                int index = 0;

                for (int i = 0; i < requests.GetLength(0); i++)
                    for (int j = 0; j < requests.GetLength(1); j++)
                        if (requests[i, j] != null && requests[i, j].GetType() == type.GetType())
                            found[index++] = requests[i, j];

                return found;
            }
        }
    }
}
