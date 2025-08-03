using System;
using MarketApp;

class Program
{
    static void Main(string[] args)
    {
        
        var product = new Product("Apple", "iPhone 14", 2400, 1800, 10);

        product.PrintInfo();
        Console.WriteLine();

        product.Sale(3);      
        product.PrintInfo();
        Console.WriteLine();

        product.Refill(5);    
        product.PrintInfo();
    }
}
