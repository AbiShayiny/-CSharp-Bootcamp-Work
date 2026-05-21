namespace Day1_Activity5_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Console.Write("Enter the width : ");
            double width = double.Parse(Console.ReadLine());

            Console.Write("Enter the height : ");
            double height = double.Parse(Console.ReadLine());

            double area = width * height;
            Console.WriteLine("Area : " + area);

            Console.Write("Enter the radius of the circle : ");
            double radius = double.Parse(Console.ReadLine());

            area = Math.PI * radius * radius;
            Console.WriteLine("Area : " +area);

            Console.ReadKey();

        }
    }
}
