using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Purchase
{
    public class Purchase
    {
        public string product{ get; set; }
        public int quantity { get; set; }
        public int price { get; set; }
        public DateTime date { get; set; }
        public Purchase(string product, int quantity,int price,DateTime date)
        {
            this.product = product;
            this.price = price;
            this.quantity = quantity;
            this.date = date;
            Console.ReadLine();
        }
        public int Summ(List<Purchase> purchases)
        {
            int summ=0;
            foreach (var purchase in purchases)
            {
                summ+= price * quantity;
            }
            return summ;
        }
        public int SummToDay(List<Purchase> purchases)
        {
            int total=0;
            foreach(var purchase in purchases )
            {
                if (date == DateTime.Today)
                {
                    total += price * quantity;
                }
            }
            return total;
        }
    }
}
