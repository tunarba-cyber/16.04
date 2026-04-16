using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _16._04
{
    internal class phone: Product
    {
        public string color;
        public string Ram;
        public double Balance;
        public phone (string brandname, string model, int price, int cost, int count, string Ram, int balance=0,string color="black") : base(brandname, model, price, cost, count)
        {
            this.color = color;
            this.Ram = Ram;
            this.Balance= balance;
        }
        public static void CallSeconds(phone phone)
        {
            int seconds = int.Parse(Console.ReadLine());
            if (phone.Balance > 0)
            {
                phone.Balance -= seconds * 0.1;
                
            }
            else
            {
                Console.WriteLine("Your balance is zero. Please recharge your phone.");
            }
        }
        public static void PayMoney(phone phone)
        {
            double add = double.Parse(Console.ReadLine());
            phone.Balance += add;
        }
    }
}
