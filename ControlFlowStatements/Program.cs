namespace ControlFlowStatements
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IfStatement();
            // IfElseIfExample();
            // SwitchStatement();
        }

        private static void IfStatement()
        {
            int number = 10;
            if (number > 5)
            {
                Console.WriteLine("Number is greater than 5");
            }
            else
            {
                Console.WriteLine("Number is less than 5");
            }
        }

        private static void IfElseIfExample()
        {
            int number = 10;
            if (number > 10)
            {
                Console.WriteLine("Number is greater than 10");
            }
            else if (number == 10)
            {
                Console.WriteLine("Number is equal to 10");
            }
            else
            {
                Console.WriteLine("Number is less than 10");
            }
        }

        private static void SwitchStatement()
        {
            int day = 3;
            switch (day)
            {
                case 1:
                    Console.WriteLine("Monday");
                    break;
                case 2:
                    Console.WriteLine("Tuesday");
                    break;
                case 3:
                    Console.WriteLine("Wednesday");
                    break;
                case 4:
                    Console.WriteLine("Thursday");
                    break;
                case 5:
                    Console.WriteLine("Friday");
                    break;
                case 6:
                    Console.WriteLine("Saturday");
                    break;
                case 7:
                    Console.WriteLine("Sunday");
                    break;
                default:
                    Console.WriteLine("Invalid day");
                    break;
            }
        }
    }
}