namespace Day1_Activity4_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Console.Write("Enter the first number: ");
            int num1 = int.Parse(Console.ReadLine());

            Console.Write("Enter the second number: ");
            int num2 = int.Parse(Console.ReadLine());

            int sum = num1 + num2;
            int difference = num1 - num2;
            int product = num1 * num2;
            double quotient =(double) num1 / num2;

            Console.WriteLine("Sum : " +sum);
            Console.WriteLine("Difference : " +difference);
            Console.WriteLine("Product : " +product);
            Console.WriteLine("Quotient : " +quotient);

            Console.ReadKey();
        }
    }
}
