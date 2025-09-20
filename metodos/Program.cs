namespace metodos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PrintSum();
        }

        private static int AddNumbers(int a, int b)
        {
            return a + b;
        }

        private static void PrintSum()
        {
            int sum = AddNumbers(5, 10);
            Console.WriteLine($"La suma es: {sum}");
        }
    }
}