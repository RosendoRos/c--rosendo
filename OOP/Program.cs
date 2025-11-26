namespace OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Person person1 = new Person("Bob1", 30, "Ally", null, new DateTime(1993,1,1));
            //Person person2 = new Person("Bob2", 31, "Ally", null, new DateTime(1993,1,1));
            //Person person3 = new Person("Bob3", 32, "Ally", null, new DateTime(1993,1,1));

            //person1.Introduce();
            //person2.Introduce();
            //person3.Introduce();

            Employee employee1 = new Employee("Eve", 89, "Teporochito", 0, new DateTime(1995, 5, 15), "Software Developer", 2500);
            Employee employee2 = new Employee("Homero", 50, "Teporochito", 1, new DateTime(1995, 5, 15), "Fisico", 100);

            employee1.Introduce();
            employee2.Introduce();
        }
    }

    public class Person
    {
        // Auto implement property
        public string Name { get; set; } = string.Empty;

        // Full property with backing field and validation
        private int _age;

        public int Age
        {
            get { return _age; }
            set {
                if (value < 0)
                {
                    throw new ArgumentException("Age no puede ser negativo");
                }
                _age = value;
            }
        }

        // Property with default value
        public string Nickname { get; set; } = "No nickname";

        // Nullable property
        public int? Couple { get; set; } = null;

        // Read only property
        public DateTime BirthDate = DateTime.Now;


        // Static property
        public static int Population { get; private set; } = 0;

        public Person()
        {
            if (this.Name.Length == 0)
            this.Name = "Unknown";
            
            Population++;
        }

        public Person(string name, int age, string nickname, int? couple, DateTime birthDate): this()
        {
            Name = name;
            Age = age;
            Nickname = nickname;
            Couple = couple;
            BirthDate = birthDate;
        }

        public virtual void Introduce()
        {
            Console.WriteLine($"Hola mi nombre es {Name} y tengo {Age} años.");
        }

    }


    public class Employee : Person
    {

        public string Position { get; set; } = "Unemployed";
        // Realizar la validacion para que el salario no sea menor al minimo
        public decimal Salary { get; set; } = 0;
        public Employee(string name, int age, string nickname, int? couple, DateTime birthDate, string position, decimal salary) 
            : base(name, age, nickname, couple, birthDate)
        {
            Position = position;
            Salary = (salary <= 278) ? 278 : salary; 
        }
        public override void Introduce()
        {
            base.Introduce();
            Console.WriteLine($"Trabajo como {Position} y mi salario es {Salary}");
        }

    }
}
