namespace ControlFlowStatements
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ifStatement();
            ifElseIf();
        }

        private static void ifStatement()
        {
            int number = 10;

            if (number > 5)
            {
                Console.WriteLine("El numero es mayor a 5");
            }
            else
            {
                Console.WriteLine("El numero es 5 o menor");
            }
        }

        private static void ifElseIf()
        {
            int number = 10;
            if (number > 10)
            {
                Console.WriteLine("El numero es mayor a 10");
            }else if (number == 10)
            {
                Console.WriteLine("El numero es 10");
            }
            else
            {
                Console.WriteLine("El numero es menor a 10");
            }
        }
    }
}
