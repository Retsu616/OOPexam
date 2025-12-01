using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Unicode;
using System.Text.Encodings.Web;

namespace LanguageSchool
{
    // Клас, що описує Курс
    public class Course
    {
        public string Title { get; set; }
        public decimal Price { get; set; }

        public Course(string title, decimal price)
        {
            Title = title;
            Price = price;
        }

        //для JSON
        public Course() { }

        public override string ToString()
        {
            return $"Курс: {Title} | Ціна: {Price} грн";
        }
    }

    // Клас, що описує Студента
    public class Student
    {
        public string LastName { get; set; }
        public string FirstName { get; set; }
        // Колекція List<T> 
        public List<Course> PurchasedCourses { get; set; }

        public Student(string lastName, string firstName)
        {
            LastName = lastName;
            FirstName = firstName;
            PurchasedCourses = new List<Course>();
        }

        public Student()
        {
            PurchasedCourses = new List<Course>();
        }

        // Додавання курсу студенту
        public void BuyCourse(Course course)
        {
            PurchasedCourses.Add(course);
        }

        // Підрахунок витрат конкретного студента
        public decimal GetTotalSpent()
        {
            return PurchasedCourses.Sum(c => c.Price);
        }
    }

    interface ISchoolService
    {
        void AddCourse(string title, decimal price);
        void RegisterStudent(string lastName, string firstName);
        decimal GetTotalRevenue();
    }

    // Клас для управління логікою школи
    public class SchoolManager : ISchoolService
    {
        public List<Course> Courses { get; set; }
        public List<Student> Students { get; set; }

        public SchoolManager()
        {
            Courses = new List<Course>();
            Students = new List<Student>();
        }

        // Додавання нового курсу
        public void AddCourse(string title, decimal price)
        {
            Courses.Add(new Course(title, price));
        }

        // Реєстрація студента
        public void RegisterStudent(string lastName, string firstName)
        {
            Students.Add(new Student(lastName, firstName));
        }

        // Підрахунок загального прибутку школи
        public decimal GetTotalRevenue()
        {
            return Students.Sum(s => s.GetTotalSpent());
        }
    }

    // JSON
    public static class DataHandler
    {
        private static string fileName = "school_data.json";

        public static void SaveData(SchoolManager manager)
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic)
                };

                string jsonString = JsonSerializer.Serialize(manager, options);
                File.WriteAllText(fileName, jsonString);
                Console.WriteLine("Дані успішно збережено у JSON.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка при збереженні: {ex.Message}");
            }
        }

        public static SchoolManager LoadData()
        {
            if (!File.Exists(fileName))
            {
                return new SchoolManager();
            }

            try
            {
                string jsonString = File.ReadAllText(fileName);
                var manager = JsonSerializer.Deserialize<SchoolManager>(jsonString);
                Console.WriteLine("Дані успішно завантажено.");
                return manager ?? new SchoolManager();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка при завантаженні: {ex.Message}");
                return new SchoolManager();
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            SchoolManager school = new SchoolManager();

            while (true)
            {
                Console.WriteLine("\n--- СИСТЕМА УПРАВЛІННЯ КУРСАМИ ІНОЗЕМНИХ МОВ ---");
                Console.WriteLine("1. Додати новий курс");
                Console.WriteLine("2. Зареєструвати студента");
                Console.WriteLine("3. Оформити покупку курсу студенту");
                Console.WriteLine("4. Знайти витрати студента за прізвищем");
                Console.WriteLine("5. Показати загальний прибуток школи");
                Console.WriteLine("6. Зберегти дані у файл");
                Console.WriteLine("7. Завантажити дані з файлу");
                Console.WriteLine("8. Вихід");
                Console.Write("Оберіть дію: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Введіть назву курсу (наприклад, English A1): ");
                        string title = Console.ReadLine();
                        Console.Write("Введіть ціну курсу: ");
                        if (decimal.TryParse(Console.ReadLine(), out decimal price))
                        {
                            school.AddCourse(title, price);
                            Console.WriteLine("Курс додано.");
                        }
                        else
                        {
                            Console.WriteLine("Некоректна ціна.");
                        }
                        break;

                    case "2":
                        Console.Write("Введіть прізвище: ");
                        string lName = Console.ReadLine();
                        Console.Write("Введіть ім'я: ");
                        string fName = Console.ReadLine();
                        school.RegisterStudent(lName, fName);
                        Console.WriteLine("Студента зареєстровано.");
                        break;

                    case "3":
                        if (school.Students.Count == 0 || school.Courses.Count == 0)
                        {
                            Console.WriteLine("Спочатку додайте курси та студентів.");
                            break;
                        }

                        Console.WriteLine("Оберіть студента (введіть прізвище):");
                        string searchName = Console.ReadLine();
                        // LINQ пошук студента
                        var student = school.Students.FirstOrDefault(s => s.LastName.Equals(searchName, StringComparison.OrdinalIgnoreCase));

                        if (student != null)
                        {
                            Console.WriteLine("Доступні курси:");
                            for (int i = 0; i < school.Courses.Count; i++)
                            {
                                Console.WriteLine($"{i + 1}. {school.Courses[i]}");
                            }
                            Console.Write("Введіть номер курсу: ");
                            if (int.TryParse(Console.ReadLine(), out int courseIndex) && courseIndex > 0 && courseIndex <= school.Courses.Count)
                            {
                                student.BuyCourse(school.Courses[courseIndex - 1]);
                                Console.WriteLine("Курс успішно додано студенту.");
                            }
                            else
                            {
                                Console.WriteLine("Невірний номер курсу.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Студента не знайдено.");
                        }
                        break;

                    case "4":
                        Console.Write("Введіть прізвище студента: ");
                        string queryName = Console.ReadLine();
                        var targetStudent = school.Students.FirstOrDefault(s => s.LastName.Equals(queryName, StringComparison.OrdinalIgnoreCase));

                        if (targetStudent != null)
                        {
                            decimal total = targetStudent.GetTotalSpent();
                            Console.WriteLine($"Студент {targetStudent.FirstName} {targetStudent.LastName}");
                            Console.WriteLine($"Куплені курси: {targetStudent.PurchasedCourses.Count}");
                            Console.WriteLine($"Загальна вартість навчання: {total} грн");
                        }
                        else
                        {
                            Console.WriteLine("Студента не знайдено.");
                        }
                        break;

                    case "5":
                        Console.WriteLine($"Загальний прибуток школи: {school.GetTotalRevenue()} грн");
                        break;

                    case "6":
                        DataHandler.SaveData(school);
                        break;

                    case "7":
                        school = DataHandler.LoadData();
                        break;

                    case "8":
                        return;

                    default:
                        Console.WriteLine("Невідома команда.");
                        break;
                }
            }
        }
    }
}