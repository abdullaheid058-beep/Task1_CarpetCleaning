namespace CarpetCleanin
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double SmallPrice = 25;
            double LargePrice = 35;

            Console.WriteLine("Enter number of small carpets: ");
            int smallCount = Convert.ToInt32(Console.ReadLine());


            Console.WriteLine("Enter number of large carpets: ");
            int largeCount = Convert.ToInt32(Console.ReadLine());

            double cost = (smallCount * SmallPrice) + (largeCount * LargePrice);
            double tax = cost * 6 / 100;
            double total = cost + tax;
            Console.WriteLine();
            Console.WriteLine("Estimate for carpet cleaning service");
            Console.WriteLine("Number of small carpets: " + smallCount);
            Console.WriteLine("Number of large carpets: " + largeCount);
            Console.WriteLine("Price per small room: $" + SmallPrice);
            Console.WriteLine("Price per large room: $" + LargePrice);
            Console.WriteLine("Cost : $" + cost);
            Console.WriteLine("Tax: $" + tax);
            Console.WriteLine("=============================");
            Console.WriteLine("Total estimate: $" + total);
            Console.WriteLine("This estimate is valid for 30 days");


        }
    }
}
