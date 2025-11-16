namespace DZ_10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Задание 1
            //var student = new { Name = "Иван Иванов", Age = 20, Group = "ИСП-231" };

            //Console.WriteLine($"Имя: {student.Name}");
            //Console.WriteLine($"Возраст: {student.Age}");
            //Console.WriteLine($"Группа: {student.Group}");

            //var students = new[]
            //{
            //    new { Name = "Наталия Заставная", Age = 19, Group = "ИСП-231" },
            //    new { Name = "Елизавета Телятникова", Age = 18, Group = "ИСП-231" },
            //    new { Name = "Виктория Ткаченко", Age = 20, Group = "ИСП-232" }
            //};

            //foreach (var s in students)
            //{
            //    Console.WriteLine($"{s.Name}, {s.Age}, {s.Group}");
            //}


            //Задание 2

            //List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20 };

            //List<int> evenNumbers = numbers.FindAll(n => n % 2 == 0);
            //List<int> multiplesOfThree = numbers.FindAll(n => n % 3 == 0);

            //Console.WriteLine("Чётные: " + string.Join(", ", evenNumbers));
            //Console.WriteLine("Кратные 3: " + string.Join(", ", multiplesOfThree));


            //Задание 3

            //List<IPrintable> printables = new List<IPrintable>
            //{
            //    new Book { Title = "Война и мир", Author = "Лев Толстой", Year = 1869 },
            //    new Magazine { Name = "National Geographic", Category = "Наука", IssueNumber = 245 },
            //    new Book { Title = "Преступление и наказание", Author = "Фёдор Достоевский", Year = 1866 },
            //    new Magazine { Name = "Forbes", Category = "Бизнес", IssueNumber = 156 }
            //};
            //foreach (var printable in printables)
            //{
            //    printable.PrintInfo();
            //}


            //Задание 4

            //string[] cities = { "Москва", "Санкт-Петербург", "Казань", "Волжский", "Калуга", "Волгоград", "Палласовка", "Калининград"};

            //var citiesK = cities.Where(city => city.StartsWith("К"));
            //var sorted = citiesK.OrderBy(city => city.Length);
            //var longCiti = cities.Where(city => city.Length > 6);

            //foreach (var city in citiesK)
            //    Console.WriteLine(city);

            //foreach (var city in sorted)
            //    Console.WriteLine(city);

            //foreach (var city in longCiti)
            //    Console.WriteLine(city);

        }
        //Задание 5
        //public static async Task<int> GetDataAsync()
        //{
        //    await Task.Delay(2000);
        //    return 42;
        //}

        //static async Task Main(string[] args)
        //{
        //    Console.WriteLine("Ждём данные…");
        //    int result = await GetDataAsync();
        //    Console.WriteLine("Данные получены!");
        //    Console.WriteLine(result);
        //}

        //Задние 6

        public static async Task<List<Student>> LoadStudentsAsync()
        {
            await Task.Delay(3000);
            return new List<Student>
            {
                new Student { Name = "Наташа Заставная", Age = 19, Faculty = "Информатика" },
                new Student { Name = "Виктория Ткаченко", Age = 18, Faculty = "Математика" }
            };
        }

        static async Task Main(string[] args)
        {
            var students = await LoadStudentsAsync();
            var teachers = new List<Teacher>
            {
                new Teacher { Name = "Лариса Васильена", Age = 45, Department = "Информатика" },
                new Teacher { Name = "Ольга Викторовна", Age = 38, Department = "Математика" }
            };

            List<IPerson> people = new List<IPerson>();
            people.AddRange(students);
            people.AddRange(teachers);

            var student20 = students.Where(s => s.Age > 20);
            var itTeach = teachers.Where(t => t.Department == "Информатика");
            var sort = people.OrderBy(p => p.Name);

            foreach (var student in student20)
                Console.WriteLine(student.GetDescription());

            foreach (var teacher in itTeach)
                Console.WriteLine(teacher.GetDescription());

            foreach (var person in sort)
                Console.WriteLine(person.Name);
        }
    }
}
