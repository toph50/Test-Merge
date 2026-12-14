namespace ConsoleApp1
{
    internal class Program
    {
        static int Calculate(int a, int b, Func<int, int, int> operation)
        {
            return operation(a, b);
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!mmmmmmmmmmmmmmm");
        }
    }
}