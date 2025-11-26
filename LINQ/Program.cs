namespace LINQ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            // LINQ Query Syntax

            var evenNumberQuery = from num in numbers
                                  where num % 2 == 0
                                  select num;

            Console.WriteLine("Even Numbers (Query Syntax): ");

            foreach (var num in evenNumberQuery)
            {
                Console.WriteLine(num);
            }


            // LINQ Method Syntax

            var evenNumberMethod = numbers.Where(num => num % 2 == 0);

            Console.WriteLine("Even Numbers (Method Syntax): ");

            foreach (var num in evenNumberMethod)
            {
                Console.WriteLine(num);
            }


            List<Student> students = new List<Student>
            {
                new Student("Alice", 20),
                new Student("Bob", 22),
                new Student("Charlie", 23),
                new Student("Diana", 21),
                new Student("Sofi", 21)
            };

            var orderedStudents = students.OrderBy(student => student.Name).ThenBy(s => s.Age).ToList();
            var orderedStudentsDesc = students.OrderByDescending(student => student.Name).ThenByDescending(s => s.Age).ToList();
            var groupedStudents = students.GroupBy(student => student.Age).ToList();

            Console.WriteLine("\n\n\nOrdered students grouped by age:\n");
            foreach (var group in groupedStudents) { 
                Console.WriteLine($"Age group: {group.Key}");
                foreach (var student in group)
                {
                    Console.WriteLine($" - {student.Name}, Age: {student.Age}");
                }
            }

        }
    }

    public class Student
    {
        public int Age { get; set; }
        public string Name { get; set; }
        public Student() { }
        public Student(string name,int age) { 
            Age = age;
            Name = name;
        }
    }

}
