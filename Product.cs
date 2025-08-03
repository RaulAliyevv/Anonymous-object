using System;

namespace MarketApp
{
   
    class BaseEntity
    {
        public string BrandName;
        public string Model;

        public BaseEntity(string brandName, string model)
        {
            BrandName = brandName;
            Model = model;
        }
    }

 
    class Product : BaseEntity
    {
        public double Price;
        public double Cost;
        public double Income;
        public int Count;


        public Product(string brandName, string model, double price, double cost, int count)
            : base(brandName, model)
        {
            this.Price = price;
            this.Cost = cost;
            this.Income = 0;

            if (count < 0)
                this.Count = 0;
            else
                this.Count = count;
        }

        public void PrintInfo()
        {
            Console.WriteLine("Product Info:");
            Console.WriteLine($"Brand: {BrandName}");
            Console.WriteLine($"Model: {Model}");
            Console.WriteLine($"Price: {Price}");
            Console.WriteLine($"Cost: {Cost}");
            Console.WriteLine($"Income: {Income}");
            Console.WriteLine($"Count: {Count}");
        }

        public void Sale(int saleCount)
        {
            if (saleCount <= 0)
            {
                Console.WriteLine("Satış üçün düzgün say daxil edilməyib.");
                return;
            }

            if (Count >= saleCount)
            {
                double profit = (Price - Cost) * saleCount;
                Income += profit;
                Count -= saleCount;
                Console.WriteLine($"{saleCount} ədəd məhsul satıldı. Gəlir: {profit} AZN.");
            }
            else
            {
                Console.WriteLine("Kifayət qədər məhsul yoxdur.");
            }
        }

        public void Refill(int refillCount)
        {
            if (refillCount <= 0)
            {
                Console.WriteLine("Əlavə ediləcək say düzgün deyil.");
                return;
            }

            Count += refillCount;
            Console.WriteLine($"{refillCount} ədəd məhsul əlavə edildi. Yeni say: {Count}");
        }
    }
}

