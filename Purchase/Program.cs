using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Purchase
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Purchase> purchases = new List<Purchase>
            {
                new Purchase("Bread",3,1,new DateTime(2025,10,30)),
                new Purchase("Milk",5,3,new DateTime(2025,10,30)),
                new Purchase("Cookie",2,12,new DateTime(2025,10,30)),
            };
            purchases.Add(new Purchase("Bread", 3, 1, new DateTime(2025, 10, 30)));
            purchases.Add(new Purchase("Milk", 5, 3, new DateTime(2025, 10, 30)));
            purchases.Add(new Purchase("Cookie", 2, 12, new DateTime(2025, 10, 30)));
        }
    }
}
