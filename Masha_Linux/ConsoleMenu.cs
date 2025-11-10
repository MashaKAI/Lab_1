using AcademyCore.Entities;
using AcademyCore.Abstractions;
using AcademyIO.Logic.FileService;
using AcademyIO.Logic;


namespace AcademyIO
{
    public class ConsoleMenu : StudentOperations
    {
        private readonly string _path = "MyData.txt";
        private readonly IFileService<Person> _personFileService;

        public ConsoleMenu()
        {
            _personFileService = new FileService();
        }

        public void Run()
        {
            while (true)
            {
                Console.WriteLine("\n    Main Menu");
                Console.WriteLine("1 – Add Student");
                Console.WriteLine("2 – See all persons");
                Console.WriteLine("3 – Percentage of 1st course students from other cities");
                Console.WriteLine("4 – Save to file");
                Console.WriteLine("5 – Load from file");
                Console.WriteLine("0 – Exit");
                Console.Write("Your choice: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": AddStudent(); break;
                    case "2": ShowPersons(); break;
                    case "3": PercentageFirstCourseFromOtherCities(); break;
                    case "4": SaveToFile(); break;
                    case "5": LoadFromFile(); break;
                    case "0": return;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid choice");
                        Console.ResetColor();
                        break;
                }
            }
        }

        private void AddStudent()
        {
            Console.WriteLine("\n    Add Student    ");
            Console.Write("First Name: "); var firstName = Console.ReadLine();
            Console.Write("Last Name: "); var lastName = Console.ReadLine();

            int course;
            while (true)
            {
                Console.Write("Course: ");
                if (int.TryParse(Console.ReadLine(), out course)) break;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("ERROR: supports only int value");
                Console.ResetColor();
            }

            Console.Write("Arrival City: "); var arrivalCity = Console.ReadLine();

            string studentId;
            while (true)
            {
                Console.Write("Student ID: ");
                studentId = Console.ReadLine();
                if (!ValidatorRegex.IsValidStudentId(studentId))
                    Console.WriteLine("StudentID must be like AB123456");
                else break;
            }

            Console.Write("Passport Series: "); var passportSeries = Console.ReadLine();

            var student = new Student(firstName, lastName, course, studentId, arrivalCity, passportSeries);
            _people.Add(student);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Student added");
            Console.ResetColor();
        }

        private void ShowPersons()
        {
            Console.WriteLine("\n    Persons ");
            if (_people.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("No persons in data");
                Console.ResetColor();
                return;
            }

            int index = 1;
            foreach (var p in _people)
            {
                Console.WriteLine($"{index++}. {p.GetInfo()}");
            }
        }

        private void SaveToFile()
        {
            _personFileService.SaveData(_path, _people.ToArray());
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Data saved to file.");
            Console.ResetColor();
        }

        private void LoadFromFile()
        {
            var loaded = _personFileService.LoadData(_path);
            _people.Clear();
            _people.AddRange(loaded);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Loaded {loaded.Length} persons from file.");
            Console.ResetColor();
        }
    }
}
