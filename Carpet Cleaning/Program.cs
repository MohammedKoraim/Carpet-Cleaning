using System;

class CarpetCleaning
{
    static void Main()
    {
         int PricePerSmallcarpet = 25;
         int PricePerLargecarpet = 35;
         decimal SalesTax = 0.06m;
         int ValidDays = 30;


        Console.Write("Numbers Of small Carpets? ");
        int smallcarpets = int.Parse(Console.ReadLine());

        Console.Write("Numbers Of Large Carpets?");
        int largecarpets = int.Parse(Console.ReadLine());

        int cost = PricePerSmallcarpet * smallcarpets + PricePerLargecarpet * largecarpets;
        decimal tax = cost * SalesTax;

        Console.WriteLine("\nEstimate for carpet cleaning service");
        Console.WriteLine($"Number of small carpets: {smallcarpets}");
        Console.WriteLine($"Number of large carpets: {largecarpets}");
        Console.WriteLine($"Price per small room: ${PricePerSmallcarpet}");
        Console.WriteLine($"Price per large room: ${PricePerLargecarpet}");
        Console.WriteLine($"Cost : ${cost}");
        Console.WriteLine($"Tax: ${tax:0.##}");
        Console.WriteLine("===============================");
        Console.WriteLine($"Total estimate: ${cost + tax:0.##}");
        Console.WriteLine($"This estimate is valid for {ValidDays} days");
    }
}