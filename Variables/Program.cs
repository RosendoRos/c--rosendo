namespace Variables
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Declaracion de variables

            int number;
            string name;

            // Inicializacion de variables
            number = 10;
            name = "John Doe";

            // Tipo de variable implicita
            var isActive = true;
            var pi = 3.14;
            var city = "New York";

            Console.WriteLine($"Number: {number}, Name: {name}");

        }
    }
}
