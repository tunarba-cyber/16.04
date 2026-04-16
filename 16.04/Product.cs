

using System.Security.Cryptography.X509Certificates;

namespace _16._04
{
    internal class Product
    {
        public string brandname;
        public string model;
        public int price;
        public int cost;
        public int income;
        public int count;
        public Product(string brandname, string model, int price, int cost, int count)
        {
            this.brandname = brandname;
            this.model = model;
            this.price = price;
            this.cost = cost;
            this.count = count;
            this.income = (price - cost) * count;
            if (count < 0)
            {
                this.count = 0;
            }


        }
        public static void PrintInfo(Product product)
        {
            Console.WriteLine($"Brand: {product.brandname}, Model: {product.model}, Price: {product.price}, Cost: {product.cost}, Count: {product.count}, Income: {product.income}");
        }
        public static void Sale(Product product, int count)
        {
            if (product.count > 0)
            {
                product.count--;
                product.income += (product.price - product.cost);
            }
            else
            {
                Console.WriteLine("say yeterli deyil");
            }
        }
        public static void RefillCount(Product product)
        {
            int addCount = int.Parse(Console.ReadLine());
            product.count += addCount;
        }
    }
}
   
