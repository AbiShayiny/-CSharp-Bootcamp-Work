using System.Transactions;

namespace Day1_Activity3_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Console.Write("Enter a temperature in celsius: "); 
            double celsius = double.Parse(Console.ReadLine());
            double fahrenheit = (celsius * 9 / 5) + 32;
           
            Console.WriteLine(celsius + "°c is equal to " + fahrenheit + "°f");

            Console.ReadKey();

        }
    }
}
